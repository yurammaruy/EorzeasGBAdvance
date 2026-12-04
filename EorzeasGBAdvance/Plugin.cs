using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dalamud.Bindings.ImGui;
using Dalamud.Configuration;
using Dalamud.Game.Command;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace FFEmu;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 3;
    public int Inches { get; set; } = 22;        // 14, 17, 22 ou 55
    public float Distance { get; set; } = 2.0f;  // distancia da tela ate o personagem
    public float Height { get; set; } = 1.3f;    // altura do centro da tela
    public bool FlipSide { get; set; } = false;  // inverte frente/tras se a tela aparecer atras
    public bool Occlusion { get; set; } = true;  // personagem "na frente" da tela quando estiver entre a camera e ela
    public bool UseEmote { get; set; } = true;   // faz o personagem usar um emote enquanto joga
    public string EmoteCommand { get; set; } = "/tomescroll";
    public float Volume { get; set; } = 0.6f;    // volume do emulador (0 a 1), teclas + e -
    public bool HideToTray { get; set; } = true; // esconde o mGBA na bandeja do sistema (perto do relogio)
    public int Language { get; set; } = 0;       // 0 = portugues (padrao), 1 = ingles, 2 = japones, 3 = alemao, 4 = frances
    public string RomFolder { get; set; } = "";  // vazio = pasta padrao do plugin
    public float IconX { get; set; } = -1f;      // posicao do icone de pausa
    public float IconY { get; set; } = -1f;

    public void ResetKeepLanguage()
    {
        var d = new Configuration();
        Inches = d.Inches; Distance = d.Distance; Height = d.Height; FlipSide = d.FlipSide; Occlusion = d.Occlusion;
        UseEmote = d.UseEmote; EmoteCommand = d.EmoteCommand; Volume = d.Volume; HideToTray = d.HideToTray;
        RomFolder = d.RomFolder; IconX = d.IconX; IconY = d.IconY;
    }
}

public sealed class Plugin : IDalamudPlugin
{
    const string PluginVersion = "1.1.1";

    // ---------- Windows API ----------
    delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
    [StructLayout(LayoutKind.Sequential)]
    struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int ptX; public int ptY; }
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr SetWindowsHookEx(int id, LowLevelKeyboardProc fn, IntPtr mod, uint thread);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int code, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] static extern int GetMessage(out MSG msg, IntPtr hWnd, uint min, uint max);
    [DllImport("user32.dll")] static extern bool PostThreadMessage(uint thread, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string? name);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int cmd);

    static bool Down(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;
    static bool GameIsForeground()
    {
        GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
        return pid == (uint)Environment.ProcessId;
    }

    const int VK_ESCAPE = 0x1B;
    const int VK_PAUSE = 0x13; // tecla Pause/Break: retoma o jogo

    // ---------- Ponte Lua (roda dentro do mGBA) ----------
    const string LuaTemplate = """
local PORT = __PORT__
local FRAME = "__FRAME__"
local server, conn
local frames = 0
local pendingLoad = nil
local paused = false
local frozen = nil
local buffer = ""

local function handle(line)
  local cmd, arg = line:match("^(%a+)%s*(%-?%d*)")
  if cmd == "K" then
    emu:setKeys(tonumber(arg) or 0)
  elseif cmd == "S" then
    emu:saveStateSlot(1)
    if conn then conn:send("SAVED\n") end
  elseif cmd == "P" then
    emu:setKeys(0)
    emu:saveStateSlot(1)
    frozen = emu:saveStateBuffer(29)
    paused = true
  elseif cmd == "U" then
    paused = false
    frozen = nil
  elseif cmd == "R" then
    local path = line:match("^R%s+(.+)$")
    if path then
      paused = false
      frozen = nil
      emu:loadFile(path)
      emu:autoloadSave()
      emu:reset()
      pendingLoad = frames + 30
    end
  end
end

local function onReceived()
  if not conn then return end
  while true do
    local data, err = conn:receive(1024)
    if not data or #data == 0 then break end
    buffer = buffer .. data
  end
  while true do
    local i = buffer:find("\n", 1, true)
    if not i then break end
    handle(buffer:sub(1, i - 1))
    buffer = buffer:sub(i + 1)
  end
end

local function onAccept()
  local s, err = server:accept()
  if err then return end
  conn = s
  conn:add("received", onReceived)
end

local function log(m)
  if console and console.log then console:log(m) end
end

local ok, e = pcall(function()
  local berr
  server, berr = socket.bind(nil, PORT)
  if not server then error("nao consegui abrir a porta " .. PORT .. ": " .. tostring(berr)) end
  server:listen()
  server:add("received", onAccept)
  log("FFEmu: ponte pronta na porta " .. PORT)
end)
if not ok then log("FFEmu ERRO: " .. tostring(e)) end

callbacks:add("frame", function()
  frames = frames + 1
  if paused and frozen then
    emu:loadStateBuffer(frozen, 29)
  end
  if frames == 20 or (pendingLoad and frames >= pendingLoad) then
    pendingLoad = nil
    emu:loadStateSlot(1)
  end
  if conn and frames % 3 == 0 then
    emu:screenshot(FRAME)
    conn:send("F\n")
  end
end)
""";

    // ---------- Controles: iguais aos configurados no mGBA ----------
    static readonly (string name, int bit)[] GbaButtons =
    {
        ("A", 1), ("B", 2), ("Select", 4), ("Start", 8), ("Right", 16), ("Left", 32), ("Up", 64), ("Down", 128), ("R", 256), ("L", 512)
    };

    // padrao do mGBA: A=X, B=Z, L=A, R=S, Start=Enter, Select=Backspace, direcional = setas
    static readonly Dictionary<int, int[]> DefaultKeys = new()
    {
        [1] = new[] { 0x58 }, [2] = new[] { 0x5A }, [4] = new[] { 0x08 }, [8] = new[] { 0x0D },
        [16] = new[] { 0x27 }, [32] = new[] { 0x25 }, [64] = new[] { 0x26 }, [128] = new[] { 0x28 },
        [256] = new[] { 0x53 }, [512] = new[] { 0x41 }
    };

    Dictionary<int, List<int>> kbKeys = new();
    bool controlsFromFile;

    // converte o codigo de tecla do Qt (usado pelo mGBA) para o codigo virtual de tecla do Windows.
    // O Qt guarda os modificadores junto do codigo: 0x20000000 = tecla do teclado numerico (keypad).
    static int QtToVk(int q)
    {
        if (q <= 0) return 0;
        bool keypad = (q & 0x20000000) != 0;
        int k = q & 0x01FFFFFF; // tira os modificadores (Shift, Ctrl, Alt, Meta, Keypad)

        if (keypad)
        {
            if (k >= '0' && k <= '9') return 0x60 + (k - '0'); // Num0..Num9
            switch (k)
            {
                case '*': return 0x6A;
                case '+': return 0x6B;
                case '-': return 0x6D;
                case '.':
                case ',': return 0x6E;
                case '/': return 0x6F;
            }
        }

        if (k >= 0x01000000)
        {
            switch (k)
            {
                case 0x01000000: return 0x1B; // Esc
                case 0x01000001: return 0x09; // Tab
                case 0x01000003: return 0x08; // Backspace
                case 0x01000004:
                case 0x01000005: return 0x0D; // Return / Enter (inclusive o Enter do teclado numerico)
                case 0x01000006: return 0x2D; // Insert
                case 0x01000007: return 0x2E; // Delete
                case 0x01000010: return 0x24; // Home
                case 0x01000011: return 0x23; // End
                case 0x01000012: return 0x25; // Left
                case 0x01000013: return 0x26; // Up
                case 0x01000014: return 0x27; // Right
                case 0x01000015: return 0x28; // Down
                case 0x01000016: return 0x21; // PageUp
                case 0x01000017: return 0x22; // PageDown
                case 0x01000020: return 0x10; // Shift
                case 0x01000021: return 0x11; // Ctrl
                case 0x01000023: return 0x12; // Alt
            }
            if (k >= 0x01000030 && k <= 0x0100003B) return 0x70 + (k - 0x01000030); // F1..F12
            return 0;
        }
        if (k >= 'A' && k <= 'Z') return k;
        if (k >= 'a' && k <= 'z') return k - 32;
        if (k >= '0' && k <= '9') return k;
        switch (k)
        {
            case ' ': return 0x20;
            case ',': return 0xBC;
            case '.': return 0xBE;
            case ';': return 0xBA;
            case '/': return 0xBF;
            case '\'': return 0xDE;
            case '[': return 0xDB;
            case ']': return 0xDD;
            case '\\': return 0xDC;
            case '-': return 0xBD;
            case '=': return 0xBB;
            case '`': return 0xC0;
        }
        return 0;
    }

    static string VkName(int vk)
    {
        if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();
        if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
        if (vk >= 0x60 && vk <= 0x69) return "Num" + (vk - 0x60);
        if (vk >= 0x70 && vk <= 0x7B) return "F" + (vk - 0x6F);
        switch (vk)
        {
            case 0x0D: return "Enter";
            case 0x08: return "Backspace";
            case 0x20: return "Space";
            case 0x09: return "Tab";
            case 0x1B: return "Esc";
            case 0x25: return "←";
            case 0x26: return "↑";
            case 0x27: return "→";
            case 0x28: return "↓";
            case 0x10: return "Shift";
            case 0x11: return "Ctrl";
            case 0x12: return "Alt";
            case 0x2D: return "Insert";
            case 0x2E: return "Delete";
            case 0x24: return "Home";
            case 0x23: return "End";
            case 0x21: return "PageUp";
            case 0x22: return "PageDown";
            case 0x6A: return "Num*";
            case 0x6B: return "Num+";
            case 0x6D: return "Num-";
            case 0x6E: return "Num.";
            case 0x6F: return "Num/";
            case 0xBC: return ",";
            case 0xBE: return ".";
            case 0xBA: return ";";
            case 0xBF: return "/";
            case 0xDE: return "'";
            case 0xDB: return "[";
            case 0xDD: return "]";
            case 0xDC: return "\\";
            case 0xBD: return "-";
            case 0xBB: return "=";
            case 0xC0: return "`";
        }
        return "0x" + vk.ToString("X2");
    }

    void ReadMgbaControls()
    {
        var map = new Dictionary<int, List<int>>();
        bool found = false;
        try
        {
            var ini = Path.Combine(EmuDir, "config.ini");
            if (File.Exists(ini))
            {
                bool inSection = false;
                foreach (var raw in File.ReadLines(ini))
                {
                    var line = raw.Trim();
                    if (line.StartsWith("["))
                    {
                        inSection = line.Contains("QT_K", StringComparison.OrdinalIgnoreCase)
                                    && line.Contains("input", StringComparison.OrdinalIgnoreCase);
                        continue;
                    }
                    if (!inSection) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    var name = line.Substring(0, eq).Trim();
                    var val = line.Substring(eq + 1).Trim();
                    foreach (var (bn, bit) in GbaButtons)
                    {
                        if (!string.Equals(name, "key" + bn, StringComparison.OrdinalIgnoreCase)) continue;
                        if (int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out var q))
                        {
                            int vk = QtToVk(q);
                            if (vk != 0)
                            {
                                if (!map.TryGetValue(bit, out var l)) map[bit] = l = new List<int>();
                                l.Add(vk);
                                found = true;
                            }
                        }
                    }
                }
            }
        }
        catch (Exception e) { log.Warning(e, "EorzeasGBAdvance: nao consegui ler os controles do mGBA"); }

        foreach (var (_, bit) in GbaButtons)
            if (!map.ContainsKey(bit)) map[bit] = new List<int>(DefaultKeys[bit]);
        kbKeys = map;
        controlsFromFile = found;
    }

    string ControlsSummary()
    {
        var parts = new List<string>();
        foreach (var (name, bit) in GbaButtons)
        {
            var keys = kbKeys.TryGetValue(bit, out var l) ? l : new List<int>(DefaultKeys[bit]);
            parts.Add(name + " = " + string.Join("/", keys.Select(VkName)));
        }
        return string.Join("   |   ", parts);
    }

    // ---------- Servicos ----------
    readonly IDalamudPluginInterface pi;
    readonly ICommandManager commands;
    readonly IFramework framework;
    readonly IGameGui gui;
    readonly IObjectTable objects;
    readonly ITextureProvider textures;
    readonly IKeyState keys;
    readonly IPluginLog log;
    readonly Configuration cfg;

    // ---------- Estado ----------
    enum PauseView { Icon, Tv }
    volatile bool active;       // emulador rodando
    volatile bool paused;       // pausado: mutado, controles devolvidos ao FF14
    PauseView pauseView = PauseView.Icon;
    volatile bool busy;         // iniciando/fechando/trocando
    long blockUntil;            // continua bloqueando teclas um instante apos pausar/fechar
    volatile bool frameReady, saved, loading, switchRequested, copyPathRequested, emoteRequested;
    bool Locked => (active && !paused) || busy || Environment.TickCount64 < Interlocked.Read(ref blockUntil);

    Process? proc;
    TcpClient? client;
    NetworkStream? stream;
    readonly object sendLock = new();
    string framePath = "";
    string currentRom = "";
    IDalamudTextureWrap? current, pending;
    IDalamudTextureWrap? iconTex, iconTexPending;
    int lastMask = -1, romIndex;
    bool escWasDown = true, resumeWas = true;
    bool showUi;
    bool iconDragging;
    long lastVolStep, lastVolApply, showVolUntil;
    bool volDirty;
    volatile bool volBusy, volPending;
    string status = "";
    string settingsMsg = "";
    string romInput = "";
    bool romInputInit;
    long reinstallArmedUntil;
    volatile bool reinstalling;

    string BaseDir => pi.GetPluginConfigDirectory();
    string EmuDir => Path.Combine(BaseDir, "mGBA");
    string RomDir => string.IsNullOrWhiteSpace(cfg.RomFolder) ? Path.Combine(BaseDir, "roms") : cfg.RomFolder;
    string MgbaExe => Path.Combine(EmuDir, "mGBA.exe");
    const string EmuVersion = "0.10.5";
    volatile bool emuReady, emuExtracting;
    string emuStatus = "";
    TrayIcon? tray;
    List<IntPtr> hiddenWindows = new();
    bool windowsShown;

    // gancho de teclado (so para segurar o Alt+Tab)
    LowLevelKeyboardProc? hookProc;
    IntPtr hook = IntPtr.Zero;
    uint hookThreadId;

    public Plugin(IDalamudPluginInterface pluginInterface, ICommandManager commandManager, IFramework fw,
                  IGameGui gameGui, IObjectTable objectTable, ITextureProvider textureProvider,
                  IKeyState keyState, IPluginLog pluginLog)
    {
        pi = pluginInterface; commands = commandManager; framework = fw; gui = gameGui;
        objects = objectTable; textures = textureProvider; keys = keyState; log = pluginLog;
        cfg = pi.GetPluginConfig() as Configuration ?? new Configuration();
        Loc.Lang = Math.Clamp(cfg.Language, 0, Loc.LangNames.Length - 1);
        status = Loc.T("st_stopped");
        ReadMgbaControls();

        commands.AddHandler("/gba", new CommandInfo(OnCommand)
        {
            HelpMessage = "/gba = window | /gba play | /gba pause | /gba resume | /gba stop"
        });
        pi.UiBuilder.Draw += Draw;
        pi.UiBuilder.OpenConfigUi += OpenUi;
        pi.UiBuilder.OpenMainUi += OpenUi;
        framework.Update += OnUpdate;

        new Thread(HookThread) { IsBackground = true, Name = "FFEmuHook" }.Start();
        Task.Run(() => EnsureEmulator());
        LoadIconTexture();
    }

    void OpenUi() => showUi = true;

    void OnCommand(string command, string args)
    {
        switch (args.Trim().ToLowerInvariant())
        {
            case "play": StartGame(); break;
            case "pause": PauseGame(); break;
            case "resume": ResumeGame(); break;
            case "stop": StopGame(); break;
            default: showUi = !showUi; break;
        }
    }

    void LoadIconTexture()
    {
        Task.Run(async () =>
        {
            try
            {
                var path = Path.Combine(pi.AssemblyLocation.DirectoryName ?? "", "pause_icon.png");
                if (!File.Exists(path)) return;
                var bytes = File.ReadAllBytes(path);
                iconTexPending = await textures.CreateFromImageAsync(bytes);
            }
            catch (Exception e) { log.Warning(e, "EorzeasGBAdvance: nao consegui carregar o icone de pausa"); }
        });
    }

    // ---------- Instalacao do emulador (primeira vez / nova versao) ----------
    void EnsureEmulator(bool force = false)
    {
        if (emuExtracting) return;
        emuExtracting = true; emuReady = false;
        try
        {
            Directory.CreateDirectory(RomDir);
            var readme = Path.Combine(RomDir, "LEIA-ME.txt");
            if (!File.Exists(readme))
                File.WriteAllText(readme,
                    "Coloque aqui os seus jogos (.gba, .gb, .gbc ou .zip) e abra o plugin com /gba.\r\n" +
                    "Put your games (.gba, .gb, .gbc or .zip) in this folder and open the plugin with /gba.\r\n" +
                    "Nenhum jogo acompanha o plugin. Use apenas jogos que voce possui legalmente.\r\n");

            var marker = Path.Combine(EmuDir, "eorzeas_gba_version.txt");
            bool upToDate = !force && File.Exists(MgbaExe) && File.Exists(marker) && File.ReadAllText(marker).Trim() == EmuVersion;
            if (!upToDate)
            {
                emuStatus = Loc.T("st_emu_installing", EmuVersion);
                var zip = Path.Combine(pi.AssemblyLocation.DirectoryName ?? "", "mGBA-" + EmuVersion + "-win32.zip");
                if (!File.Exists(zip)) throw new FileNotFoundException(Loc.T("err_zip_missing", zip));
                Directory.CreateDirectory(EmuDir);
                ZipFile.ExtractToDirectory(zip, EmuDir, true);
                var lic = Path.Combine(pi.AssemblyLocation.DirectoryName ?? "", "mGBA-LICENSE.txt");
                if (File.Exists(lic)) File.Copy(lic, Path.Combine(EmuDir, "LICENSE-mGBA.txt"), true);
                File.WriteAllText(marker, EmuVersion);
            }
            emuReady = File.Exists(MgbaExe);
            emuStatus = emuReady ? Loc.T("st_emu_ready", EmuVersion) : Loc.T("err_no_exe");
            ReadMgbaControls();
        }
        catch (Exception e)
        {
            log.Error(e, "EorzeasGBAdvance: falha ao instalar o mGBA");
            emuStatus = Loc.T("st_emu_error", e.Message);
        }
        finally { emuExtracting = false; }
    }

    // Reinstala o mGBA e restaura as configuracoes basicas (mantem jogos, saves, estados e o idioma)
    void ReinstallAll()
    {
        if (reinstalling) return;
        reinstalling = true;
        Task.Run(() =>
        {
            try
            {
                emuStatus = Loc.T("st_reinstalling");
                if (active || busy) { active = false; paused = false; ShutdownCore(false); }
                cfg.ResetKeepLanguage();
                pi.SavePluginConfig(cfg);
                romInputInit = false;
                if (Directory.Exists(EmuDir))
                {
                    foreach (var entry in Directory.EnumerateFileSystemEntries(EmuDir).ToList())
                    {
                        var n = Path.GetFileName(entry);
                        if (n.Equals("states", StringComparison.OrdinalIgnoreCase) || n.Equals("saves", StringComparison.OrdinalIgnoreCase)) continue;
                        try { if (Directory.Exists(entry)) Directory.Delete(entry, true); else File.Delete(entry); } catch { }
                    }
                }
                emuExtracting = false;
                EnsureEmulator(true);
                if (emuReady) emuStatus = Loc.T("st_reinstalled");
            }
            catch (Exception e) { log.Error(e, "EorzeasGBAdvance: falha ao reinstalar"); emuStatus = Loc.T("st_error", e.Message); }
            finally { reinstalling = false; }
        });
    }

    void InstallDotNet()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/k \"winget install --id Microsoft.DotNet.SDK.10 -e --accept-package-agreements --accept-source-agreements\"",
                UseShellExecute = true
            };
            Process.Start(psi);
            settingsMsg = Loc.T("set_dotnet_started");
        }
        catch (Exception e) { settingsMsg = e.Message; }
    }

    // ---------- Gancho do Alt+Tab ----------
    void HookThread()
    {
        hookThreadId = GetCurrentThreadId();
        hookProc = HookProc;
        hook = SetWindowsHookEx(13, hookProc, GetModuleHandle(null), 0);
        while (GetMessage(out _, IntPtr.Zero, 0, 0) > 0) { }
        if (hook != IntPtr.Zero) UnhookWindowsHookEx(hook);
    }

    IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam)
    {
        try
        {
            if (code >= 0 && Locked && GameIsForeground())
            {
                int vk = Marshal.ReadInt32(lParam);
                int flags = Marshal.ReadInt32(lParam, 8);
                if (vk == 0x09 && (flags & 0x20) != 0) // Tab com Alt apertado
                {
                    int msg = (int)wParam;
                    if (msg == 0x104 || msg == 0x100) switchRequested = true;
                    return (IntPtr)1; // engole: o Windows nao troca de janela
                }
            }
        }
        catch { }
        return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
    }

    // ---------- Roms ----------
    List<string> Roms()
    {
        try
        {
            var ext = new[] { ".gba", ".gb", ".gbc", ".zip", ".7z" };
            return Directory.EnumerateFiles(RomDir)
                .Where(f => ext.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch { return new List<string>(); }
    }

    // ---------- Iniciar / pausar / parar / trocar ----------
    void StartGame()
    {
        if (active || busy) return;
        var roms = Roms();
        if (!emuReady || !File.Exists(MgbaExe)) { status = Loc.T("st_emu_not_ready", emuStatus); return; }
        if (roms.Count == 0) { status = Loc.T("st_no_roms"); return; }
        ReadMgbaControls();
        busy = true; status = Loc.T("st_opening");
        var rom = roms[((romIndex % roms.Count) + roms.Count) % roms.Count];
        Task.Run(() =>
        {
            try { StartCore(rom); }
            catch (Exception e) { log.Error(e, "EorzeasGBAdvance: falha ao iniciar"); status = Loc.T("st_error", e.Message); ShutdownCore(false); }
            finally { busy = false; }
        });
    }

    // ESC: pausa silenciosa. A TV some, o emulador e mutado e um icone aparece no canto da tela.
    void PauseGame()
    {
        if (!active || paused || busy) return;
        pauseView = PauseView.Icon;
        paused = true;
        lastMask = 0;
        Send("K 0");
        Send("P");
        ApplyVolume(); // muta
        Interlocked.Exchange(ref blockUntil, Environment.TickCount64 + 400);
        status = Loc.T("st_paused");
    }

    void OpenPausedTv()
    {
        if (!active || !paused) return;
        pauseView = PauseView.Tv;
        status = Loc.T("st_paused_tv");
    }

    void MinimizeToIcon()
    {
        if (!active || !paused) return;
        pauseView = PauseView.Icon;
        status = Loc.T("st_paused");
    }

    void ResumeGame()
    {
        if (!active || !paused) return;
        escWasDown = true; resumeWas = true;
        lastMask = -1;
        Send("U");
        paused = false;
        ApplyVolume(); // desmuta
        emoteRequested = true;
        status = Loc.T("st_playing", Path.GetFileName(currentRom));
    }

    void StopGame()
    {
        if (!active || busy) return;
        active = false; paused = false; busy = true; status = Loc.T("st_saving");
        Task.Run(() =>
        {
            ShutdownCore(true);
            Interlocked.Exchange(ref blockUntil, Environment.TickCount64 + 400);
            busy = false; status = Loc.T("st_stopped");
        });
    }

    void SwitchGame()
    {
        if (!active || busy) return;
        var roms = Roms();
        if (roms.Count < 2) return;
        busy = true;
        romIndex = (romIndex + 1) % roms.Count;
        var rom = roms[romIndex];
        currentRom = rom;
        status = Loc.T("st_switching", Path.GetFileName(rom));
        Task.Run(() =>
        {
            try
            {
                saved = false;
                Send("S");
                var sw = Stopwatch.StartNew();
                while (!saved && sw.ElapsedMilliseconds < 2500) Thread.Sleep(25);
                Thread.Sleep(200);
                Send("R " + rom.Replace('\\', '/'));
                status = Loc.T("st_playing", Path.GetFileName(rom));
            }
            catch (Exception e) { log.Error(e, "EorzeasGBAdvance: falha ao trocar"); status = Loc.T("st_error", e.Message); }
            finally { busy = false; }
        });
    }

    const int BridgePort = 52013;

    string BridgePath() => Path.Combine(EmuDir, "GBA_ponte.lua");

    void WriteBridge()
    {
        var cfgDir = pi.GetPluginConfigDirectory();
        Directory.CreateDirectory(cfgDir);
        framePath = Path.Combine(cfgDir, "frame.png");
        File.WriteAllText(BridgePath(), LuaTemplate
            .Replace("__PORT__", BridgePort.ToString())
            .Replace("__FRAME__", framePath.Replace('\\', '/')));
    }

    Process LaunchMgba(string rom, string luaPath, bool withScript)
    {
        var args = withScript ? $"--script \"{luaPath}\" \"{rom}\"" : $"\"{rom}\"";
        var psi = new ProcessStartInfo
        {
            FileName = MgbaExe,
            Arguments = args,
            UseShellExecute = true,
            WorkingDirectory = EmuDir
        };
        return Process.Start(psi) ?? throw new Exception(Loc.T("err_open_fail"));
    }

    void StartCore(string rom)
    {
        WriteBridge();
        var luaPath = BridgePath();
        currentRom = rom;

        // Tenta abrir o mGBA ja com o script (versoes mais novas do mGBA aceitam --script).
        // O mGBA 0.10.5 nao aceita e fecha na hora: nesse caso abrimos sem a opcao e o script e carregado a mao.
        proc = LaunchMgba(rom, luaPath, true);
        try { if (proc.WaitForExit(1500)) proc = LaunchMgba(rom, luaPath, false); } catch { }
        var running = proc;
        status = Loc.T("st_opening");

        var wait = Stopwatch.StartNew();
        bool stepShown = false;
        while (client == null)
        {
            if (running.HasExited)
                throw new Exception(Loc.T("err_closed_before"));
            try
            {
                var t = new TcpClient();
                t.Connect(IPAddress.Loopback, BridgePort);
                client = t;
            }
            catch { Thread.Sleep(500); }
            if (client == null && !stepShown && wait.Elapsed.TotalSeconds > 6)
            {
                stepShown = true;
                status = Loc.T("st_script_step", luaPath);
                copyPathRequested = true;
            }
            if (client == null && wait.Elapsed.TotalSeconds > 300)
                throw new Exception(Loc.T("err_timeout"));
        }
        stream = client.GetStream();
        var s = stream;
        new Thread(() => ReadLoop(s)) { IsBackground = true }.Start();

        Thread.Sleep(400);
        HideEmulator();
        SetForegroundWindow(Process.GetCurrentProcess().MainWindowHandle);

        lastMask = -1; escWasDown = true; resumeWas = true; frameReady = false; paused = false;
        active = true; emoteRequested = true;
        ApplyVolume();
        status = Loc.T("st_playing", Path.GetFileName(rom));
    }

    // ---------- Esconder o mGBA perto do relogio ----------
    void HideEmulator()
    {
        try
        {
            var p = proc; if (p == null) return;
            if (cfg.HideToTray)
            {
                hiddenWindows = TrayIcon.TopWindows((uint)p.Id, true);
                TrayIcon.SetVisible(hiddenWindows, false);
                windowsShown = false;
                var ico = Path.Combine(pi.AssemblyLocation.DirectoryName ?? "", "tray.ico");
                tray?.Dispose();
                tray = new TrayIcon("Eorzeas GBAdvance - mGBA", ico, ToggleEmulatorWindows);
            }
            else
            {
                for (int i = 0; i < 20; i++)
                {
                    p.Refresh();
                    if (p.MainWindowHandle != IntPtr.Zero) { ShowWindow(p.MainWindowHandle, 7); break; }
                    Thread.Sleep(100);
                }
            }
        }
        catch (Exception e) { log.Warning(e, "EorzeasGBAdvance: nao consegui esconder o mGBA"); }
    }

    void ToggleEmulatorWindows()
    {
        windowsShown = !windowsShown;
        TrayIcon.SetVisible(hiddenWindows, windowsShown);
    }

    void ReadLoop(NetworkStream s)
    {
        try
        {
            var sr = new StreamReader(s, Encoding.ASCII);
            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                if (line == "F") frameReady = true;
                else if (line == "SAVED") saved = true;
            }
        }
        catch { }
    }

    void Send(string text)
    {
        try
        {
            var st = stream; if (st == null) return;
            var b = Encoding.ASCII.GetBytes(text + "\n");
            lock (sendLock) st.Write(b, 0, b.Length);
        }
        catch { }
    }

    void ShutdownCore(bool saveFirst)
    {
        try
        {
            if (saveFirst && proc != null && !proc.HasExited && stream != null)
            {
                saved = false;
                Send("S");
                var sw = Stopwatch.StartNew();
                while (!saved && sw.ElapsedMilliseconds < 2500) Thread.Sleep(25);
                Thread.Sleep(250);
            }
        }
        catch { }
        active = false; paused = false;
        try
        {
            if (proc != null && !proc.HasExited)
            {
                TrayIcon.CloseAll((uint)proc.Id);
                if (!proc.WaitForExit(2500))
                {
                    proc.CloseMainWindow();
                    if (!proc.WaitForExit(2500)) proc.Kill();
                }
            }
        }
        catch { }
        try { tray?.Dispose(); } catch { }
        tray = null; hiddenWindows = new List<IntPtr>();
        try { client?.Close(); } catch { }
        proc = null; client = null; stream = null;
    }

    // ---------- Loop do jogo (a cada frame do FF14) ----------
    void OnUpdate(IFramework _)
    {
        if (emoteRequested)
        {
            emoteRequested = false;
            if (cfg.UseEmote && active && !paused)
            {
                try { ChatSender.Send(cfg.EmoteCommand); } catch (Exception e) { log.Warning(e, "EorzeasGBAdvance: emote falhou"); }
            }
        }

        if (!active && !Locked) return;

        bool typing = false;
        if (active)
        {
            try { typing = ChatInput.IsTyping(); } catch { typing = false; }

            if (proc == null || proc.HasExited)
            {
                active = false; paused = false; status = Loc.T("st_emu_closed"); ShutdownCore(false); return;
            }
            if (frameReady && !loading) LoadFrame();

            bool fg = GameIsForeground();
            long nowMs = Environment.TickCount64;
            bool esc = Down(VK_ESCAPE);
            bool escEdge = esc && !escWasDown; escWasDown = esc;

            if (!paused && fg && !typing) HandleVolumeKeys(nowMs);
            if (nowMs - lastVolApply > 2000) { lastVolApply = nowMs; ApplyVolume(); }

            if (!paused)
            {
                if (switchRequested) { switchRequested = false; SwitchGame(); }

                if (fg && !typing)
                {
                    if (escEdge) PauseGame();
                    else
                    {
                        int mask = 0;
                        foreach (var (_, bit) in GbaButtons)
                            if (kbKeys.TryGetValue(bit, out var list))
                                foreach (var vk in list)
                                    if (Down(vk)) { mask |= bit; break; }
                        if (mask != lastMask) { lastMask = mask; Send("K " + mask); }
                    }
                }
                else if (lastMask != 0) { lastMask = 0; Send("K 0"); }
            }
            else if (fg && !typing)
            {
                bool rk = Down(VK_PAUSE);
                bool rkEdge = rk && !resumeWas; resumeWas = rk;
                if (rkEdge) ResumeGame();
            }
        }

        // Bloqueia o personagem enquanto joga: zera as teclas para o FF14.
        // Quando o jogador esta digitando no chat, nada e bloqueado nem enviado ao emulador.
        if (Locked && !typing)
        {
            bool enterBound = kbKeys.Values.Any(l => l.Contains(0x0D));
            foreach (var vk in keys.GetValidVirtualKeys())
            {
                if ((int)vk == 0x0D && !enterBound) continue; // Enter livre para abrir o chat
                keys[vk] = false;
            }
        }
    }

    // ---------- Volume (teclas + e -) ----------
    void HandleVolumeKeys(long now)
    {
        bool up = Down(0x6B) || Down(0xBB);   // + do teclado numerico ou da linha de cima
        bool dn = Down(0x6D) || Down(0xBD);   // - do teclado numerico ou da linha de cima
        if (up == dn)
        {
            if (volDirty) { volDirty = false; pi.SavePluginConfig(cfg); }
            return;
        }
        if (now - lastVolStep < 110) return;
        lastVolStep = now;
        float v = Math.Clamp(cfg.Volume + (up ? 0.05f : -0.05f), 0f, 1f);
        cfg.Volume = MathF.Round(v * 20f) / 20f;
        volDirty = true;
        showVolUntil = now + 1500;
        ApplyVolume();
    }

    // Aplica o volume no mGBA (zero quando o jogo esta pausado)
    void ApplyVolume()
    {
        var p = proc;
        if (p == null) return;
        if (volBusy) { volPending = true; return; }
        int pid;
        try { pid = p.Id; } catch { return; }
        float v = paused ? 0f : cfg.Volume;
        volBusy = true;
        Task.Run(() =>
        {
            try { AppVolume.Set(pid, v); }
            catch (Exception e) { log.Debug(e, "EorzeasGBAdvance: volume"); }
            finally
            {
                volBusy = false;
                if (volPending) { volPending = false; ApplyVolume(); }
            }
        });
    }

    void LoadFrame()
    {
        frameReady = false; loading = true;
        var path = framePath;
        Task.Run(async () =>
        {
            try
            {
                byte[] bytes;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var ms = new MemoryStream()) { fs.CopyTo(ms); bytes = ms.ToArray(); }
                var wrap = await textures.CreateFromImageAsync(bytes);
                Interlocked.Exchange(ref pending, wrap)?.Dispose();
            }
            catch { /* leitura no meio da escrita: ignora e pega o proximo quadro */ }
            finally { loading = false; }
        });
    }

    // ---------- Desenho ----------
    void Draw()
    {
        if (copyPathRequested) { copyPathRequested = false; try { ImGui.SetClipboardText(BridgePath()); } catch { } }

        var ip = Interlocked.Exchange(ref iconTexPending, null);
        if (ip != null) { iconTex?.Dispose(); iconTex = ip; }

        DrawWorldScreen();

        if (active && paused)
        {
            if (pauseView == PauseView.Icon) DrawPauseIcon();
            else DrawPauseBar();
        }

        if (active && Environment.TickCount64 < showVolUntil)
        {
            var disp = ImGui.GetIO().DisplaySize;
            ImGui.GetBackgroundDrawList().AddText(new Vector2(disp.X / 2f - 60f, disp.Y * 0.10f), 0xFFFFFFFF,
                $"Volume: {(int)MathF.Round(cfg.Volume * 100f)}%");
        }
        if (showUi) DrawSettings();
    }

    void DrawWorldScreen()
    {
        var p = Interlocked.Exchange(ref pending, null);
        if (p != null) { current?.Dispose(); current = p; }
        var tex = current;
        if (!active || tex == null) return;
        if (paused && pauseView == PauseView.Icon) return; // pausa silenciosa: so o icone aparece

        var me = objects.LocalPlayer;
        if (me == null) return;

        float rot = me.Rotation;
        var fwd = new Vector3(MathF.Sin(rot), 0, MathF.Cos(rot));
        if (cfg.FlipSide) fwd = -fwd;
        var right = new Vector3(-fwd.Z, 0, fwd.X);

        // 1 jarda do FF14 ~ 1 metro. Proporcao da tela do GBA: 3:2
        float diag = cfg.Inches * 0.0254f;
        float w = diag * 3f / MathF.Sqrt(13f);
        float h = diag * 2f / MathF.Sqrt(13f);
        float m = diag * 0.04f; // moldura
        var center = me.Position + fwd * cfg.Distance + new Vector3(0, cfg.Height, 0);

        Vector3 Pt(float sx, float sy, float margin) =>
            center + right * (sx * (w / 2 + margin)) + new Vector3(0, sy * (h / 2 + margin), 0);

        var world = new[]
        {
            Pt(-1, 1, 0), Pt(1, 1, 0), Pt(1, -1, 0), Pt(-1, -1, 0),      // imagem
            Pt(-1, 1, m), Pt(1, 1, m), Pt(1, -1, m), Pt(-1, -1, m)       // moldura
        };
        var s = new Vector2[8];
        for (int i = 0; i < 8; i++)
            if (!gui.WorldToScreen(world[i], out s[i])) return; // fora da tela

        var dl = ImGui.GetBackgroundDrawList();

        Vector2 a = s[0], b = s[1], c = s[2], d = s[3];
        float cross = (b.X - a.X) * (d.Y - a.Y) - (b.Y - a.Y) * (d.X - a.X);
        bool frontVisible = cross >= 0;

        // Visto por tras: so um painel preto
        if (!frontVisible)
        {
            dl.AddQuadFilled(s[4], s[5], s[6], s[7], 0xFF0A0A0A);
            return;
        }

        uint tint = paused ? 0xFF9A9A9A : 0xFFFFFFFF;
        void DrawTv()
        {
            dl.AddQuadFilled(s[4], s[5], s[6], s[7], 0xFF101010);
            dl.AddImageQuad(tex.Handle, a, b, c, d,
                new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1), tint);
        }
        void Strip(float x0, float y0, float x1, float y1)
        {
            if (x1 <= x0 || y1 <= y0) return;
            dl.PushClipRect(new Vector2(x0, y0), new Vector2(x1, y1), true);
            DrawTv();
            dl.PopClipRect();
        }

        // Visto pela frente: a TV esta atras do personagem. Recorta um retangulo do tamanho do corpo
        // para o personagem aparecer "na frente" da tela (aproximacao).
        Vector2 fs = default, hs = default;
        bool hasBody = cfg.Occlusion
            && gui.WorldToScreen(me.Position, out fs)
            && gui.WorldToScreen(me.Position + new Vector3(0, 1.8f, 0), out hs);
        float hpx = MathF.Abs(fs.Y - hs.Y);
        if (!hasBody || hpx < 4f)
        {
            DrawTv();
            return;
        }
        float cx = (fs.X + hs.X) / 2f;
        float hw = hpx * 0.22f;
        float top = MathF.Min(fs.Y, hs.Y), bottom = MathF.Max(fs.Y, hs.Y);
        var disp = ImGui.GetIO().DisplaySize;
        Strip(0, 0, cx - hw, disp.Y);
        Strip(cx + hw, 0, disp.X, disp.Y);
        Strip(cx - hw, 0, cx + hw, top);
        Strip(cx - hw, bottom, cx + hw, disp.Y);
    }

    // Icone de pausa: arraste para mover, um clique abre a tela pausada.
    // Animacao bem suave (flutua devagar, pulso discreto) e uma aura translucida em volta, sem bordas bruscas.
    float hoverAnim;
    void DrawPauseIcon()
    {
        var tex = iconTex;
        if (tex == null) return;
        var io = ImGui.GetIO();
        var disp = io.DisplaySize;
        const float w = 86f, h = 55f, pad = 40f;
        if (cfg.IconX < 0f || cfg.IconY < 0f) { cfg.IconX = 20f; cfg.IconY = disp.Y - h - 130f; }
        cfg.IconX = Math.Clamp(cfg.IconX, 0f, Math.Max(0f, disp.X - w - pad * 2));
        cfg.IconY = Math.Clamp(cfg.IconY, 0f, Math.Max(0f, disp.Y - h - pad * 2));

        ImGui.SetNextWindowPos(new Vector2(cfg.IconX, cfg.IconY), ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(w + pad * 2, h + pad * 2), ImGuiCond.Always);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        var flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoSavedSettings
                    | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoMove;
        bool open = ImGui.Begin("##egba_pauseicon", flags);
        ImGui.PopStyleVar();
        if (open)
        {
            ImGui.SetCursorPos(new Vector2(pad, pad));
            ImGui.InvisibleButton("##egba_iconbtn", new Vector2(w, h));
            bool hovered = ImGui.IsItemHovered();
            if (ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left, 3f))
            {
                iconDragging = true;
                cfg.IconX += io.MouseDelta.X;
                cfg.IconY += io.MouseDelta.Y;
            }
            if (ImGui.IsItemDeactivated())
            {
                if (iconDragging) { iconDragging = false; pi.SavePluginConfig(cfg); }
                else OpenPausedTv();
            }
            if (hovered && !iconDragging) ImGui.SetTooltip(Loc.T("icon_tip"));

            var dl = ImGui.GetWindowDrawList();
            var wp = ImGui.GetWindowPos();
            float t = (float)ImGui.GetTime();

            // movimentos suaves: flutuacao lenta + um "respiro" de escala bem discreto
            hoverAnim += ((hovered ? 1f : 0f) - hoverAnim) * 0.12f;
            float bob = MathF.Sin(t * 2f * MathF.PI / 4.6f) * 2.0f;
            float breathe = 0.5f - 0.5f * MathF.Cos(t * 2f * MathF.PI / 7.0f);     // 0..1, devagar
            float cyc = t % 14f;
            float ping = cyc < 1.8f ? cyc / 1.8f : -1f;                             // pulso a cada 14 s
            float pingE = ping >= 0f ? MathF.Pow(MathF.Sin(ping * MathF.PI), 2f) : 0f;
            float scale = 1f + 0.018f * breathe + 0.05f * pingE + 0.04f * hoverAnim;

            var c = wp + new Vector2(pad + w / 2f, pad + h / 2f + bob);
            var half = new Vector2(w * scale / 2f, h * scale / 2f);

            // aura translucida em volta (varias camadas bem fracas, sem borda dura)
            float glow = 0.75f + 0.25f * breathe + 0.45f * pingE + 0.25f * hoverAnim;
            const int layers = 9;
            for (int i = layers; i >= 1; i--)
            {
                float f = i / (float)layers;                  // 1 = camada mais externa
                float grow = 3.6f * i;
                float a = 15f * glow * MathF.Pow(1f - f, 1.4f) + 1.5f * glow;
                uint alpha = (uint)Math.Clamp(a, 0f, 60f);
                uint col = (alpha << 24) | 0x00FF8CB4u;       // lavanda suave (ABGR)
                dl.AddRectFilled(c - half - new Vector2(grow, grow), c + half + new Vector2(grow, grow), col, 10f + grow * 0.9f);
            }

            dl.AddImage(tex.Handle, c - half, c + half, new Vector2(0, 0), new Vector2(1, 1), 0xFFFFFFFFu);
        }
        ImGui.End();
    }

    // Barra pequena quando a tela pausada esta aberta
    void DrawPauseBar()
    {
        var disp = ImGui.GetIO().DisplaySize;
        ImGui.SetNextWindowPos(new Vector2(disp.X / 2f, 26f), ImGuiCond.Always, new Vector2(0.5f, 0f));
        var flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoSavedSettings
                    | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoMove;
        if (ImGui.Begin("##egba_pausebar", flags))
        {
            ImGui.TextColored(new Vector4(1f, 0.85f, 0.45f, 1f), Loc.T("bar_paused"));
            ImGui.SameLine();
            if (ImGui.Button(Loc.T("btn_resume"))) ResumeGame();
            ImGui.SameLine();
            if (ImGui.Button(Loc.T("btn_minimize"))) MinimizeToIcon();
        }
        ImGui.End();
    }

    // ---------- Janela do plugin (abas) ----------
    void DrawSettings()
    {
        ImGui.SetNextWindowSize(new Vector2(620, 680), ImGuiCond.FirstUseEver);
        if (!ImGui.Begin("Eorzeas GBAdvance v" + PluginVersion + " - Lirou Chiken", ref showUi)) { ImGui.End(); return; }

        bool save = false;
        if (ImGui.BeginTabBar("##egba_tabs"))
        {
            if (ImGui.BeginTabItem(Loc.T("tab_play"))) { DrawTabPlay(ref save); ImGui.EndTabItem(); }
            if (ImGui.BeginTabItem(Loc.T("tab_settings"))) { DrawTabSettings(ref save); ImGui.EndTabItem(); }
            if (ImGui.BeginTabItem(Loc.T("tab_language"))) { DrawTabLanguage(ref save); ImGui.EndTabItem(); }
            if (ImGui.BeginTabItem(Loc.T("tab_credits"))) { Credits.Draw(); ImGui.EndTabItem(); }
            ImGui.EndTabBar();
        }

        if (save) pi.SavePluginConfig(cfg);
        ImGui.End();
    }

    void DrawTabPlay(ref bool save)
    {
        var gold = new Vector4(1f, 0.85f, 0.45f, 1f);
        ImGui.TextColored(gold, Loc.T("notice_hud"));
        ImGui.Separator();

        ImGui.TextWrapped(Loc.T("rom_folder", RomDir));
        if (ImGui.Button(Loc.T("open_roms")))
        {
            try { Directory.CreateDirectory(RomDir); Process.Start(new ProcessStartInfo { FileName = RomDir, UseShellExecute = true }); } catch { }
        }
        if (emuStatus.Length > 0) ImGui.TextWrapped(emuStatus);

        var roms = Roms();
        var label = roms.Count == 0 ? Loc.T("no_rom") : Path.GetFileName(roms[((romIndex % roms.Count) + roms.Count) % roms.Count]);
        if (ImGui.BeginCombo(Loc.T("game"), label))
        {
            for (int i = 0; i < roms.Count; i++)
                if (ImGui.Selectable(Path.GetFileName(roms[i]), i == romIndex)) romIndex = i;
            ImGui.EndCombo();
        }

        ImGui.Text(Loc.T("screen_size"));
        foreach (var n in new[] { 14, 17, 22, 55 })
        {
            ImGui.SameLine();
            if (ImGui.RadioButton($"{n}\"", cfg.Inches == n)) { cfg.Inches = n; save = true; }
        }

        var dist = cfg.Distance;
        if (ImGui.SliderFloat(Loc.T("distance"), ref dist, 0.5f, 8f)) { cfg.Distance = dist; save = true; }
        var hgt = cfg.Height;
        if (ImGui.SliderFloat(Loc.T("height"), ref hgt, 0f, 4f)) { cfg.Height = hgt; save = true; }
        float vol = cfg.Volume * 100f;
        if (ImGui.SliderFloat(Loc.T("volume"), ref vol, 0f, 100f)) { cfg.Volume = MathF.Round(vol) / 100f; save = true; ApplyVolume(); }

        var flip = cfg.FlipSide;
        if (ImGui.Checkbox(Loc.T("flip"), ref flip)) { cfg.FlipSide = flip; save = true; }
        var occ = cfg.Occlusion;
        if (ImGui.Checkbox(Loc.T("occlusion"), ref occ)) { cfg.Occlusion = occ; save = true; }
        var useEmote = cfg.UseEmote;
        if (ImGui.Checkbox(Loc.T("use_emote"), ref useEmote)) { cfg.UseEmote = useEmote; save = true; }
        var emote = cfg.EmoteCommand;
        if (ImGui.InputText(Loc.T("emote_cmd"), ref emote, 40)) { cfg.EmoteCommand = emote; save = true; }
        var tryHide = cfg.HideToTray;
        if (ImGui.Checkbox(Loc.T("hide_tray"), ref tryHide)) { cfg.HideToTray = tryHide; save = true; }

        ImGui.Separator();
        if (ImGui.Button(Loc.T("btn_play"))) StartGame();
        ImGui.SameLine();
        if (ImGui.Button(paused ? Loc.T("btn_resume") : Loc.T("btn_pause"))) { if (paused) ResumeGame(); else PauseGame(); }
        ImGui.SameLine();
        if (ImGui.Button(Loc.T("btn_save_close"))) StopGame();
        ImGui.SameLine();
        if (ImGui.Button(Loc.T("btn_copy_script"))) copyPathRequested = true;
        ImGui.TextWrapped(Loc.T("status", status));

        ImGui.Separator();
        ImGui.TextColored(gold, Loc.T("controls_header"));
        ImGui.TextWrapped(ControlsSummary());
        if (!controlsFromFile) ImGui.TextWrapped(Loc.T("controls_default"));
        ImGui.TextWrapped(Loc.T("controls_hint"));
        if (ImGui.Button(Loc.T("btn_reload_controls"))) ReadMgbaControls();
        ImGui.Spacing();
        ImGui.TextWrapped(Loc.T("help_pad"));
        ImGui.TextWrapped(Loc.T("help_pause"));
        ImGui.TextWrapped(Loc.T("help_chat"));
        ImGui.TextWrapped(Loc.T("help_volume"));
        ImGui.TextWrapped(Loc.T("help_alttab"));
        ImGui.TextWrapped(Loc.T("help_tray"));
    }

    void DrawTabSettings(ref bool save)
    {
        var gold = new Vector4(1f, 0.85f, 0.45f, 1f);

        // pasta raiz das ROMs
        ImGui.TextColored(gold, Loc.T("set_rom_root"));
        if (!romInputInit) { romInput = RomDir; romInputInit = true; }
        ImGui.InputText("##romroot", ref romInput, 260);
        if (ImGui.Button(Loc.T("set_apply")))
        {
            try
            {
                var pth = romInput.Trim();
                if (pth.Length > 0)
                {
                    Directory.CreateDirectory(pth);
                    cfg.RomFolder = pth; save = true; romIndex = 0;
                    settingsMsg = Loc.T("set_rom_ok");
                }
            }
            catch (Exception e) { settingsMsg = e.Message; }
        }
        ImGui.SameLine();
        if (ImGui.Button(Loc.T("set_default")))
        {
            try
            {
                cfg.RomFolder = ""; save = true; romIndex = 0;
                romInput = RomDir; Directory.CreateDirectory(RomDir);
                settingsMsg = Loc.T("set_rom_ok");
            }
            catch (Exception e) { settingsMsg = e.Message; }
        }
        ImGui.SameLine();
        if (ImGui.Button(Loc.T("open_roms")))
        {
            try { Directory.CreateDirectory(RomDir); Process.Start(new ProcessStartInfo { FileName = RomDir, UseShellExecute = true }); } catch { }
        }

        ImGui.Separator();
        ImGui.TextColored(gold, Loc.T("set_dotnet_title"));
        ImGui.TextWrapped(Loc.T("set_dotnet_desc"));
        if (ImGui.Button(Loc.T("set_dotnet_btn"))) InstallDotNet();

        ImGui.Separator();
        ImGui.TextColored(gold, Loc.T("set_reinstall_title"));
        ImGui.TextWrapped(Loc.T("set_reinstall_desc"));
        bool armed = Environment.TickCount64 < reinstallArmedUntil;
        if (ImGui.Button(armed ? Loc.T("set_reinstall_confirm") : Loc.T("set_reinstall_btn")))
        {
            if (armed) { reinstallArmedUntil = 0; ReinstallAll(); }
            else reinstallArmedUntil = Environment.TickCount64 + 5000;
        }

        if (emuStatus.Length > 0) { ImGui.Spacing(); ImGui.TextWrapped(emuStatus); }
        if (settingsMsg.Length > 0) ImGui.TextWrapped(settingsMsg);
    }

    void DrawTabLanguage(ref bool save)
    {
        ImGui.TextColored(new Vector4(1f, 0.85f, 0.45f, 1f), Loc.T("lang_title"));
        for (int i = 0; i < Loc.LangNames.Length; i++)
        {
            if (ImGui.RadioButton(Loc.LangNames[i], Loc.Lang == i))
            {
                Loc.Lang = i; cfg.Language = i; save = true;
                status = Loc.T("st_stopped");
            }
        }
        ImGui.Spacing();
        ImGui.TextWrapped(Loc.T("lang_note"));
    }

    public void Dispose()
    {
        framework.Update -= OnUpdate;
        pi.UiBuilder.Draw -= Draw;
        pi.UiBuilder.OpenConfigUi -= OpenUi;
        pi.UiBuilder.OpenMainUi -= OpenUi;
        commands.RemoveHandler("/gba");

        active = false; paused = false;
        try { ShutdownCore(true); } catch { }
        if (hookThreadId != 0) PostThreadMessage(hookThreadId, 0x0012, IntPtr.Zero, IntPtr.Zero);

        current?.Dispose();
        iconTex?.Dispose();
        Interlocked.Exchange(ref pending, null)?.Dispose();
        Interlocked.Exchange(ref iconTexPending, null)?.Dispose();
        try { tray?.Dispose(); } catch { }
        pi.SavePluginConfig(cfg);
    }
}

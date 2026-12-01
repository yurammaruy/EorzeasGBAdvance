using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public int Version { get; set; } = 2;
    public int Inches { get; set; } = 22;        // 14, 17, 22 ou 55
    public float Distance { get; set; } = 2.0f;  // distancia da tela ate o personagem
    public float Height { get; set; } = 1.3f;    // altura do centro da tela
    public bool FlipSide { get; set; } = false;  // inverte frente/tras se a tela aparecer atras
    public bool Occlusion { get; set; } = true;  // personagem "na frente" da tela quando estiver entre a camera e ela
    public bool UseEmote { get; set; } = true;   // faz o personagem usar um emote enquanto joga
    public string EmoteCommand { get; set; } = "/tomescroll";
    public bool UsePad { get; set; } = true;     // aceita controle (XInput)
    public float Volume { get; set; } = 0.6f;    // volume do emulador (0 a 1), teclas + e -
    public bool HideToTray { get; set; } = true; // esconde o mGBA na bandeja do sistema (perto do relogio)
    public int Language { get; set; } = 0;       // idioma dos creditos (0 = portugues)
}

public sealed class Plugin : IDalamudPlugin
{
    // ---------- Windows API ----------
    delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
    [StructLayout(LayoutKind.Sequential)]
    struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int ptX; public int ptY; }
    [StructLayout(LayoutKind.Sequential)]
    struct XINPUT_GAMEPAD { public ushort wButtons; public byte bLeftTrigger; public byte bRightTrigger; public short sThumbLX; public short sThumbLY; public short sThumbRX; public short sThumbRY; }
    [StructLayout(LayoutKind.Sequential)]
    struct XINPUT_STATE { public uint dwPacketNumber; public XINPUT_GAMEPAD Gamepad; }
    [DllImport("xinput1_4.dll")] static extern uint XInputGetState(uint index, out XINPUT_STATE state);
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

    // GBA: A=1 B=2 Select=4 Start=8 Direita=16 Esquerda=32 Cima=64 Baixo=128 R=256 L=512
    static readonly (int vk, int bit)[] KeyMap =
    {
        (0x58, 1),   // X  -> A
        (0x5A, 2),   // Z  -> B
        (0x08, 4),   // Backspace -> Select
        (0x0D, 8),   // Enter -> Start
        (0x27, 16),  // seta direita
        (0x25, 32),  // seta esquerda
        (0x26, 64),  // seta cima
        (0x28, 128), // seta baixo
        (0x45, 256), // E -> R
        (0x51, 512), // Q -> L
    };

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
    volatile bool active;       // emulador rodando e tela visivel
    volatile bool paused;       // pausado: controles devolvidos ao FF14, tela continua visivel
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
    int lastMask = -1, romIndex;
    bool escWasDown = true, padComboWas = true, resumeWas = true;
    bool showUi;
    string BaseDir => pi.GetPluginConfigDirectory();
    string EmuDir => Path.Combine(BaseDir, "mGBA");
    string RomDir => Path.Combine(BaseDir, "roms");
    string MgbaExe => Path.Combine(EmuDir, "mGBA.exe");
    const string EmuVersion = "0.10.5";
    volatile bool emuReady, emuExtracting;
    string emuStatus = "";
    TrayIcon? tray;
    List<IntPtr> hiddenWindows = new();
    bool windowsShown;
    long lastVolStep, lastVolApply, showVolUntil;
    bool volDirty;
    volatile bool volBusy;
    string status = "Parado.";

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

        commands.AddHandler("/gba", new CommandInfo(OnCommand)
        {
            HelpMessage = "/gba = configuracoes | /gba play | /gba pause | /gba resume | /gba stop (salva e fecha)"
        });
        pi.UiBuilder.Draw += Draw;
        pi.UiBuilder.OpenConfigUi += OpenUi;
        pi.UiBuilder.OpenMainUi += OpenUi;
        framework.Update += OnUpdate;

        new Thread(HookThread) { IsBackground = true, Name = "FFEmuHook" }.Start();
        Task.Run(() => EnsureEmulator());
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
                emuStatus = "Instalando o mGBA " + EmuVersion + " (so na primeira vez)...";
                var zip = Path.Combine(pi.AssemblyLocation.DirectoryName ?? "", "mGBA-" + EmuVersion + "-win32.zip");
                if (!File.Exists(zip)) throw new FileNotFoundException("Arquivo do mGBA nao encontrado dentro do plugin: " + zip);
                Directory.CreateDirectory(EmuDir);
                ZipFile.ExtractToDirectory(zip, EmuDir, true);
                var lic = Path.Combine(pi.AssemblyLocation.DirectoryName ?? "", "mGBA-LICENSE.txt");
                if (File.Exists(lic)) File.Copy(lic, Path.Combine(EmuDir, "LICENSE-mGBA.txt"), true);
                File.WriteAllText(marker, EmuVersion);
            }
            emuReady = File.Exists(MgbaExe);
            emuStatus = emuReady ? "mGBA " + EmuVersion + " pronto." : "Erro: mGBA.exe nao foi encontrado depois da instalacao.";
        }
        catch (Exception e)
        {
            log.Error(e, "EorzeasGBAdvance: falha ao instalar o mGBA");
            emuStatus = "Erro ao instalar o mGBA: " + e.Message;
        }
        finally { emuExtracting = false; }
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
        if (!emuReady || !File.Exists(MgbaExe)) { status = "O mGBA ainda nao esta instalado. " + emuStatus; return; }
        if (roms.Count == 0) { status = "Nenhuma ROM encontrada. Coloque seus jogos na pasta de ROMs (botao 'Abrir pasta de ROMs')."; return; }
        busy = true; status = "Abrindo...";
        var rom = roms[((romIndex % roms.Count) + roms.Count) % roms.Count];
        Task.Run(() =>
        {
            try { StartCore(rom); }
            catch (Exception e) { log.Error(e, "FFEmu: falha ao iniciar"); status = "Erro: " + e.Message; ShutdownCore(false); }
            finally { busy = false; }
        });
    }

    void PauseGame()
    {
        if (!active || paused || busy) return;
        paused = true;
        lastMask = 0;
        Send("K 0");
        Send("P");
        Interlocked.Exchange(ref blockUntil, Environment.TickCount64 + 400);
        status = "PAUSADO. Controles devolvidos ao FF14. Para voltar: tecla Pause/Break, Voltar+Start no controle, botao Retomar ou /gba resume.";
    }

    void ResumeGame()
    {
        if (!active || !paused) return;
        escWasDown = true; padComboWas = true; resumeWas = true;
        lastMask = -1;
        Send("U");
        paused = false;
        emoteRequested = true;
        status = "Jogando: " + Path.GetFileName(currentRom);
    }

    void StopGame()
    {
        if (!active || busy) return;
        active = false; paused = false; busy = true; status = "Salvando e fechando...";
        Task.Run(() =>
        {
            ShutdownCore(true);
            Interlocked.Exchange(ref blockUntil, Environment.TickCount64 + 400);
            busy = false; status = "Parado.";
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
        status = "Trocando para: " + Path.GetFileName(rom);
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
                status = "Jogando: " + Path.GetFileName(rom);
            }
            catch (Exception e) { log.Error(e, "FFEmu: falha ao trocar"); status = "Erro: " + e.Message; }
            finally { busy = false; }
        });
    }

    const int BridgePort = 52013;

    string BridgePath()
    {
        return Path.Combine(EmuDir, "GBA_ponte.lua");
    }

    void WriteBridge()
    {
        var cfgDir = pi.GetPluginConfigDirectory();
        Directory.CreateDirectory(cfgDir);
        framePath = Path.Combine(cfgDir, "frame.png");
        File.WriteAllText(BridgePath(), LuaTemplate
            .Replace("__PORT__", BridgePort.ToString())
            .Replace("__FRAME__", framePath.Replace('\\', '/')));
    }

    void StartCore(string rom)
    {
        WriteBridge();
        var luaPath = BridgePath();
        currentRom = rom;

        var psi = new ProcessStartInfo
        {
            FileName = MgbaExe,
            Arguments = $"\"{rom}\"",
            UseShellExecute = true,
            WorkingDirectory = Path.GetDirectoryName(MgbaExe) ?? ""
        };
        proc = Process.Start(psi) ?? throw new Exception("Nao consegui abrir o mGBA.");
        var running = proc;

        status = "PASSO NECESSARIO: no mGBA, menu Ferramentas (Tools) > Scripting > Arquivo (File) > Carregar script, e escolha o arquivo GBA_ponte.lua. O caminho ja foi copiado: cole com Ctrl+V. (" + luaPath + ")";
        copyPathRequested = true;

        var wait = Stopwatch.StartNew();
        while (client == null)
        {
            if (running.HasExited)
                throw new Exception("O mGBA foi fechado antes de carregar o script.");
            try
            {
                var t = new TcpClient();
                t.Connect(IPAddress.Loopback, BridgePort);
                client = t;
            }
            catch { Thread.Sleep(500); }
            if (client == null && wait.Elapsed.TotalSeconds > 300)
                throw new Exception("Tempo esgotado esperando o script do mGBA.");
        }
        stream = client.GetStream();
        var s = stream;
        new Thread(() => ReadLoop(s)) { IsBackground = true }.Start();

        Thread.Sleep(400);
        HideEmulator();
        SetForegroundWindow(Process.GetCurrentProcess().MainWindowHandle);

        lastMask = -1; escWasDown = true; padComboWas = true; resumeWas = true; frameReady = false; paused = false;
        active = true; emoteRequested = true;
        status = "Jogando: " + Path.GetFileName(rom);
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
                tray = new TrayIcon("Eorzeas GBAdvance - mGBA (clique para mostrar/esconder)", ico, ToggleEmulatorWindows);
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

    // ---------- Controle (XInput) ----------
    bool ReadPad(out int mask, out bool combo)
    {
        mask = 0; combo = false;
        if (!cfg.UsePad) return false;
        try
        {
            for (uint i = 0; i < 4; i++)
            {
                if (XInputGetState(i, out var st) != 0) continue;
                var g = st.Gamepad;
                int b = g.wButtons;
                bool back = (b & 0x20) != 0, start = (b & 0x10) != 0;
                combo = back && start;
                if (!combo) { if (back) mask |= 4; if (start) mask |= 8; }
                if ((b & 0x2000) != 0 || (b & 0x8000) != 0) mask |= 1;   // B ou Y -> A
                if ((b & 0x1000) != 0 || (b & 0x4000) != 0) mask |= 2;   // A ou X -> B
                if ((b & 0x08) != 0 || g.sThumbLX > 12000) mask |= 16;
                if ((b & 0x04) != 0 || g.sThumbLX < -12000) mask |= 32;
                if ((b & 0x01) != 0 || g.sThumbLY > 12000) mask |= 64;
                if ((b & 0x02) != 0 || g.sThumbLY < -12000) mask |= 128;
                if ((b & 0x200) != 0 || g.bRightTrigger > 100) mask |= 256; // RB/RT -> R
                if ((b & 0x100) != 0 || g.bLeftTrigger > 100) mask |= 512;  // LB/LT -> L
                return true;
            }
        }
        catch { }
        return false;
    }

    // ---------- Loop do jogo (a cada frame do FF14) ----------
    void OnUpdate(IFramework _)
    {
        if (emoteRequested)
        {
            emoteRequested = false;
            if (cfg.UseEmote && active && !paused)
            {
                try { ChatSender.Send(cfg.EmoteCommand); } catch (Exception e) { log.Warning(e, "FFEmu: emote falhou"); }
            }
        }

        if (!active && !Locked) return;

        if (active)
        {
            if (proc == null || proc.HasExited) { active = false; paused = false; status = "O mGBA foi fechado."; ShutdownCore(false); return; }
            if (frameReady && !loading) LoadFrame();

            bool fg = GameIsForeground();
            long nowMs = Environment.TickCount64;
            if (!paused && fg) HandleVolumeKeys(nowMs);
            if (nowMs - lastVolApply > 2000) { lastVolApply = nowMs; ApplyVolume(); }
            int padMask = 0; bool combo = false;
            if (fg) ReadPad(out padMask, out combo);
            bool comboEdge = combo && !padComboWas; padComboWas = combo;

            if (!paused)
            {
                if (switchRequested) { switchRequested = false; SwitchGame(); }

                if (fg)
                {
                    bool esc = Down(VK_ESCAPE);
                    bool escEdge = esc && !escWasDown; escWasDown = esc;
                    if (escEdge || comboEdge) PauseGame();
                    else
                    {
                        int mask = padMask;
                        foreach (var (vk, bit) in KeyMap) if (Down(vk)) mask |= bit;
                        if (mask != lastMask) { lastMask = mask; Send("K " + mask); }
                    }
                }
                else if (lastMask != 0) { lastMask = 0; Send("K 0"); }
            }
            else if (fg)
            {
                bool rk = Down(VK_PAUSE);
                bool rkEdge = rk && !resumeWas; resumeWas = rk;
                if (rkEdge || comboEdge) ResumeGame();
            }
        }

        // Bloqueia o personagem enquanto joga: zera todas as teclas para o FF14
        if (Locked)
            foreach (var vk in keys.GetValidVirtualKeys()) keys[vk] = false;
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

    void ApplyVolume()
    {
        var p = proc;
        if (p == null || volBusy) return;
        int pid;
        try { pid = p.Id; } catch { return; }
        float v = cfg.Volume;
        volBusy = true;
        Task.Run(() =>
        {
            try { AppVolume.Set(pid, v); }
            catch (Exception e) { log.Debug(e, "FFEmu: volume"); }
            finally { volBusy = false; }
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
        DrawWorldScreen();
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

    void DrawSettings()
    {
        ImGui.SetNextWindowSize(new Vector2(560, 620), ImGuiCond.FirstUseEver);
        if (!ImGui.Begin("Eorzeas GBAdvance v1.0 - Lirou Chiken", ref showUi)) { ImGui.End(); return; }

        bool save = false;

        ImGui.TextWrapped("Pasta de ROMs: " + RomDir);
        if (ImGui.Button("Abrir pasta de ROMs"))
        {
            try { Directory.CreateDirectory(RomDir); Process.Start(new ProcessStartInfo { FileName = RomDir, UseShellExecute = true }); } catch { }
        }
        ImGui.SameLine();
        if (ImGui.Button("Reinstalar mGBA")) Task.Run(() => EnsureEmulator(true));
        if (emuStatus.Length > 0) ImGui.TextWrapped(emuStatus);
        ImGui.Separator();

        var roms = Roms();
        var label = roms.Count == 0 ? "(nenhuma ROM)" : Path.GetFileName(roms[((romIndex % roms.Count) + roms.Count) % roms.Count]);
        if (ImGui.BeginCombo("Jogo", label))
        {
            for (int i = 0; i < roms.Count; i++)
                if (ImGui.Selectable(Path.GetFileName(roms[i]), i == romIndex)) romIndex = i;
            ImGui.EndCombo();
        }

        ImGui.Text("Tamanho da tela:");
        foreach (var n in new[] { 14, 17, 22, 55 })
        {
            ImGui.SameLine();
            if (ImGui.RadioButton($"{n}\"", cfg.Inches == n)) { cfg.Inches = n; save = true; }
        }

        var dist = cfg.Distance;
        if (ImGui.SliderFloat("Distancia", ref dist, 0.5f, 8f)) { cfg.Distance = dist; save = true; }
        var hgt = cfg.Height;
        if (ImGui.SliderFloat("Altura", ref hgt, 0f, 4f)) { cfg.Height = hgt; save = true; }
        var flip = cfg.FlipSide;
        if (ImGui.Checkbox("Inverter lado (se a tela aparecer atras do personagem)", ref flip)) { cfg.FlipSide = flip; save = true; }
        var occ = cfg.Occlusion;
        if (ImGui.Checkbox("Personagem na frente da tela (oclusao aproximada)", ref occ)) { cfg.Occlusion = occ; save = true; }
        var useEmote = cfg.UseEmote;
        if (ImGui.Checkbox("Usar emote enquanto joga", ref useEmote)) { cfg.UseEmote = useEmote; save = true; }
        var emote = cfg.EmoteCommand;
        if (ImGui.InputText("Comando do emote", ref emote, 40)) { cfg.EmoteCommand = emote; save = true; }
        float vol = cfg.Volume * 100f;
        if (ImGui.SliderFloat("Volume do emulador (%)", ref vol, 0f, 100f)) { cfg.Volume = MathF.Round(vol) / 100f; save = true; ApplyVolume(); }
        var tryHide = cfg.HideToTray;
        if (ImGui.Checkbox("Esconder o mGBA perto do relogio (bandeja do sistema)", ref tryHide)) { cfg.HideToTray = tryHide; save = true; }
        var usePad = cfg.UsePad;
        if (ImGui.Checkbox("Usar controle (Xbox/XInput)", ref usePad)) { cfg.UsePad = usePad; save = true; }

        ImGui.Separator();
        if (ImGui.Button("Jogar")) StartGame();
        ImGui.SameLine();
        if (ImGui.Button(paused ? "Retomar" : "Pausar")) { if (paused) ResumeGame(); else PauseGame(); }
        ImGui.SameLine();
        if (ImGui.Button("Salvar e fechar")) StopGame();
        ImGui.SameLine();
        if (ImGui.Button("Copiar caminho do script")) copyPathRequested = true;
        ImGui.TextWrapped("Status: " + status);
        ImGui.Separator();
        ImGui.TextWrapped("Teclado: setas = direcional | X = A | Z = B | Enter = Start | Backspace = Select | Q = L | E = R");
        ImGui.TextWrapped("Controle: direcional/analogico esquerdo | B,Y = A | A,X = B | LB/LT = L | RB/RT = R | Start | Voltar = Select");
        ImGui.TextWrapped("Volume: teclas + e - enquanto joga (do teclado numerico ou da linha de cima).");
        ImGui.TextWrapped("ESC (ou Voltar+Start no controle) = PAUSA e devolve os controles ao FF14. Pause/Break (ou Voltar+Start) = retoma.");
        ImGui.TextWrapped("Alt+Tab = proximo jogo da pasta | Salvar e fechar = salva o estado e fecha o mGBA");
        ImGui.TextWrapped("O mGBA fica escondido na bandeja do sistema (perto do relogio): clique no icone para mostrar ou esconder.");

        ImGui.Separator();
        if (ImGui.CollapsingHeader("Créditos / Credits / クレジット / Danksagung / Crédits"))
        {
            int lang = cfg.Language;
            Credits.Draw(ref lang);
            if (lang != cfg.Language) { cfg.Language = lang; save = true; }
        }

        if (save) pi.SavePluginConfig(cfg);
        ImGui.End();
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
        Interlocked.Exchange(ref pending, null)?.Dispose();
        try { tray?.Dispose(); } catch { }
        pi.SavePluginConfig(cfg);
    }
}

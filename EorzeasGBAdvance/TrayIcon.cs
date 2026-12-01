using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace FFEmu;

// Icone na bandeja do sistema (perto do relogio) + utilitarios para esconder/fechar as janelas do mGBA.
internal sealed class TrayIcon : IDisposable
{
    const uint WM_USER = 0x0400, WM_TRAY = WM_USER + 1, WM_CLOSE = 0x0010, WM_QUIT = 0x0012;
    const uint WM_LBUTTONUP = 0x0202, WM_RBUTTONUP = 0x0205;
    const uint NIM_ADD = 0, NIM_DELETE = 2, NIF_MESSAGE = 1, NIF_ICON = 2, NIF_TIP = 4;

    delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    delegate bool EnumProc(IntPtr hWnd, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct WNDCLASSEX
    {
        public uint cbSize; public uint style; public WndProcDelegate lpfnWndProc; public int cbClsExtra; public int cbWndExtra;
        public IntPtr hInstance; public IntPtr hIcon; public IntPtr hCursor; public IntPtr hbrBackground;
        public string? lpszMenuName; public string lpszClassName; public IntPtr hIconSm;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct NOTIFYICONDATA
    {
        public int cbSize; public IntPtr hWnd; public uint uID; public uint uFlags; public uint uCallbackMessage; public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
        public uint dwState; public uint dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string szInfo;
        public uint uTimeoutOrVersion;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string szInfoTitle;
        public uint dwInfoFlags; public Guid guidItem; public IntPtr hBalloonIcon;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int ptX; public int ptY; }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern ushort RegisterClassEx(ref WNDCLASSEX wc);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool UnregisterClass(string name, IntPtr inst);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateWindowEx(uint exStyle, string cls, string name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);
    [DllImport("user32.dll")] static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr hWnd);
    [DllImport("user32.dll")] static extern int GetMessage(out MSG msg, IntPtr hWnd, uint min, uint max);
    [DllImport("user32.dll")] static extern bool TranslateMessage(ref MSG msg);
    [DllImport("user32.dll")] static extern IntPtr DispatchMessage(ref MSG msg);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadImage(IntPtr inst, string name, uint type, int cx, int cy, uint flags);
    [DllImport("user32.dll")] static extern IntPtr LoadIcon(IntPtr inst, IntPtr name);
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr icon);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern bool Shell_NotifyIcon(uint message, ref NOTIFYICONDATA data);
    [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string? name);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] static extern bool PostThreadMessage(uint thread, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr lParam);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr hWnd);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int cmd);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);

    readonly Action onClick;
    WndProcDelegate? wndProc;
    uint threadId;
    long lastClick;

    public TrayIcon(string tooltip, string icoPath, Action onClick)
    {
        this.onClick = onClick;
        var t = new Thread(() => Run(tooltip, icoPath)) { IsBackground = true, Name = "EGBATray" };
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
    }

    void Run(string tooltip, string icoPath)
    {
        threadId = GetCurrentThreadId();
        wndProc = Proc;
        var inst = GetModuleHandle(null);
        var cls = "EGBATray_" + Environment.ProcessId + "_" + Environment.TickCount64;
        var wc = new WNDCLASSEX
        {
            cbSize = (uint)Marshal.SizeOf<WNDCLASSEX>(),
            lpfnWndProc = wndProc,
            hInstance = inst,
            lpszClassName = cls
        };
        if (RegisterClassEx(ref wc) == 0) return;
        var hwnd = CreateWindowEx(0, cls, "EGBA", 0, 0, 0, 0, 0, new IntPtr(-3) /* HWND_MESSAGE */, IntPtr.Zero, inst, IntPtr.Zero);
        if (hwnd == IntPtr.Zero) { UnregisterClass(cls, inst); return; }

        IntPtr hIcon = IntPtr.Zero; bool ownIcon = false;
        if (File.Exists(icoPath))
        {
            hIcon = LoadImage(IntPtr.Zero, icoPath, 1 /* IMAGE_ICON */, 16, 16, 0x10 /* LR_LOADFROMFILE */);
            ownIcon = hIcon != IntPtr.Zero;
        }
        if (hIcon == IntPtr.Zero) hIcon = LoadIcon(IntPtr.Zero, new IntPtr(32512) /* IDI_APPLICATION */);

        var nid = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = hwnd, uID = 1, uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage = WM_TRAY, hIcon = hIcon,
            szTip = tooltip.Length > 120 ? tooltip.Substring(0, 120) : tooltip,
            szInfo = "", szInfoTitle = ""
        };
        Shell_NotifyIcon(NIM_ADD, ref nid);

        while (GetMessage(out var msg, IntPtr.Zero, 0, 0) > 0)
        {
            TranslateMessage(ref msg);
            DispatchMessage(ref msg);
        }

        Shell_NotifyIcon(NIM_DELETE, ref nid);
        DestroyWindow(hwnd);
        UnregisterClass(cls, inst);
        if (ownIcon) DestroyIcon(hIcon);
    }

    IntPtr Proc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == WM_TRAY)
        {
            uint ev = (uint)(lParam.ToInt64() & 0xFFFF);
            if (ev == WM_LBUTTONUP || ev == WM_RBUTTONUP)
            {
                long now = Environment.TickCount64;
                if (now - lastClick > 300)
                {
                    lastClick = now;
                    try { onClick(); } catch { }
                }
            }
            return IntPtr.Zero;
        }
        return DefWindowProc(hWnd, msg, wParam, lParam);
    }

    public void Dispose()
    {
        if (threadId != 0) PostThreadMessage(threadId, WM_QUIT, IntPtr.Zero, IntPtr.Zero);
    }

    // ---------- janelas de um processo ----------
    public static List<IntPtr> TopWindows(uint pid, bool visibleWithTitleOnly)
    {
        var list = new List<IntPtr>();
        EnumWindows((h, l) =>
        {
            GetWindowThreadProcessId(h, out var p);
            if (p == pid && (!visibleWithTitleOnly || (IsWindowVisible(h) && GetWindowTextLength(h) > 0))) list.Add(h);
            return true;
        }, IntPtr.Zero);
        return list;
    }

    public static void SetVisible(IEnumerable<IntPtr> windows, bool visible)
    {
        IntPtr first = IntPtr.Zero;
        foreach (var h in windows)
        {
            ShowWindow(h, visible ? 9 /* SW_RESTORE */ : 0 /* SW_HIDE */);
            if (first == IntPtr.Zero) first = h;
        }
        if (visible && first != IntPtr.Zero) SetForegroundWindow(first);
    }

    public static void CloseAll(uint pid)
    {
        foreach (var h in TopWindows(pid, false)) PostMessage(h, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
    }
}

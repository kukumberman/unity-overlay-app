using System;
using System.Runtime.InteropServices;

public static class User32
{
    public const string DLL_NAME = "user32.dll";

    [DllImport(DLL_NAME)]
    public static extern IntPtr GetActiveWindow();

    [DllImport(DLL_NAME)]
    public static extern IntPtr GetForegroundWindow();

    [DllImport(DLL_NAME)]
    public static extern bool GetWindowDisplayAffinity(IntPtr hWnd, out int pdwAffinity);

    [DllImport(DLL_NAME)]
    public static extern bool SetWindowDisplayAffinity(IntPtr hWnd, int dwAffinity);

    [DllImport(DLL_NAME)]
    public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport(DLL_NAME)]
    public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport(DLL_NAME)]
    public static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int x,
        int y,
        int cx,
        int cy,
        uint uFlags
    );

    [DllImport(DLL_NAME)]
    public static extern IntPtr SetWindowsHookEx(
        int idHook,
        HOOKPROC lpfn,
        IntPtr hmod,
        uint dwThreadId
    );

    [DllImport(DLL_NAME)]
    public static extern IntPtr CallNextHookEx(
        IntPtr hhk,
        int nCode,
        IntPtr wParam,
        ref IntPtr lParam
    );

    [DllImport(DLL_NAME)]
    public static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport(DLL_NAME)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport(DLL_NAME)]
    public static extern IntPtr FindWindowEx(
        IntPtr hWndParent,
        IntPtr hWndChildAfter,
        string lpszClass,
        string lpszWindow
    );

    [DllImport(DLL_NAME)]
    public static extern bool IsWindow(IntPtr hWnd);

    [DllImport(DLL_NAME)]
    public static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport(DLL_NAME)]
    public static extern bool IsIconic(IntPtr hWnd);

    [DllImport(DLL_NAME)]
    public static extern bool IsZoomed(IntPtr hWnd);

    [DllImport(DLL_NAME)]
    public static extern bool EnumWindows(WNDENUMPROC lpEnumFunc, IntPtr lParam);

    [DllImport(DLL_NAME)]
    public static extern int GetWindowThreadProcessId(IntPtr hWnd, out IntPtr lpdwProcessId);

    [DllImport(DLL_NAME)]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

    [DllImport(DLL_NAME)]
    public static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport(DLL_NAME, CharSet = CharSet.Unicode)]
    public static extern int GetWindowText(
        IntPtr hWnd,
        System.Text.StringBuilder lpString,
        int nMaxCount
    );

    public static string GetWindowText(IntPtr hWnd)
    {
        int length = GetWindowTextLength(hWnd) + 2;
        var sb = new System.Text.StringBuilder(length);
        int count = GetWindowText(hWnd, sb, length);
        return sb.ToString(0, count);
    }

    public const int GWL_EXSTYLE = -20;
    public const int GWL_STYLE = -16;

    public const int WS_EX_LAYERED = 0x80000;
    public const int WS_EX_TRANSPARENT = 0x20;
    public const int WS_EX_TOOLWINDOW = 0x80;
    public const int WS_EX_TOPMOST = 0x8;

    public const int WS_DISABLED = 0x08000000;

    public const int HWND_TOPMOST = -1;
    public const int HWND_NOTOPMOST = -2;

    public const int WH_GETMESSAGE = 3;

    public const int WDA_NONE = 0;
    public const int WDA_MONITOR = 0x1;
    public const int WDA_EXCLUDEFROMCAPTURE = 0x11;

    public delegate IntPtr HOOKPROC(int code, IntPtr wParam, IntPtr lParam);
    public delegate bool WNDENUMPROC(IntPtr hwnd, IntPtr lParam);
}

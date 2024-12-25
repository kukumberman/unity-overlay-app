using System;
using System.Runtime.InteropServices;

public static class Dwmapi
{
    public const string DLL_NAME = "dwmapi.dll";

    [DllImport(DLL_NAME)]
    public static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    [DllImport(DLL_NAME)]
    public static extern int DwmGetWindowAttribute(
        IntPtr hwnd,
        int dwAttribute,
        out int pvAttribute,
        int cbAttribute
    );

    [DllImport(DLL_NAME)]
    public static extern int DwmGetWindowAttribute(
        IntPtr hwnd,
        int dwAttribute,
        out RECT pvAttribute,
        int cbAttribute
    );

    public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
    public const int DWMWA_CLOAKED = 14;
    public const int DWM_CLOAKED_SHELL = 2;
}

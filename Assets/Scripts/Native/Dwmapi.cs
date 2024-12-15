using System;
using System.Runtime.InteropServices;

public static class Dwmapi
{
    public const string DLL_NAME = "dwmapi.dll";

    [DllImport(DLL_NAME)]
    public static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);
}

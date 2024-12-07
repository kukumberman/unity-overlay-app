using System;
using System.Runtime.InteropServices;

public static class Dwmapi
{
    public const string DLL_NAME = "dwmapi.dll";

    [StructLayout(LayoutKind.Sequential)]
    public struct Margins
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    [DllImport(DLL_NAME)]
    public static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref Margins margins);
}

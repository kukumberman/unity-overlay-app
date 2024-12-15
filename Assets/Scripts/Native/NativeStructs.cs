using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
public struct MARGINS
{
    public int cxLeftWidth;
    public int cxRightWidth;
    public int cyTopHeight;
    public int cyBottomHeight;
}

[StructLayout(LayoutKind.Sequential)]
public struct MSG
{
    public IntPtr hwnd;
    public uint message;
    public IntPtr wParam;
    public IntPtr lParam;
    public int time;
    public POINT pt;
    public int lPrivate;
}

[StructLayout(LayoutKind.Sequential)]
public struct POINT
{
    public int x;
    public int y;

    public override readonly string ToString()
    {
        return string.Format("({0}, {1})", x, y);
    }
}

[StructLayout(LayoutKind.Sequential)]
public struct RECT
{
    public int left;
    public int top;
    public int right;
    public int bottom;

    public override readonly string ToString()
    {
        return string.Format(
            "(x:{0}, y:{1}, width:{2}, height:{3})",
            left,
            top,
            right - left,
            bottom - top
        );
    }
}

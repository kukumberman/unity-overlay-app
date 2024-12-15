using System;
using System.Runtime.InteropServices;
using System.Text;

public static class Shell32
{
    public const string DLL_NAME = "shell32.dll";

    [DllImport(DLL_NAME)]
    public static extern void DragQueryPoint(IntPtr hDrop, out POINT pt);

    [DllImport(DLL_NAME, CharSet = CharSet.Auto)]
    public static extern uint DragQueryFile(
        IntPtr hDrop,
        uint iFile,
        StringBuilder lpszFile,
        uint cch
    );

    [DllImport(DLL_NAME)]
    public static extern void DragFinish(IntPtr hDrop);

    [DllImport(DLL_NAME)]
    public static extern void DragAcceptFiles(IntPtr hWnd, bool fAccept);
}

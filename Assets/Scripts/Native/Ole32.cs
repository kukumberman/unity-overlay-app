using System;
using System.Runtime.InteropServices;

public static class Ole32
{
    public const string DLL_NAME = "ole32.dll";

    [DllImport(DLL_NAME)]
    public static extern uint RegisterDragDrop(
        IntPtr hwnd,
        [MarshalAs(UnmanagedType.Interface)] IOleDropTarget dropTarget
    );

    [DllImport(DLL_NAME)]
    public static extern uint RevokeDragDrop(IntPtr hwnd);

    [DllImport(DLL_NAME)]
    public static extern uint OleInitialize(IntPtr pvReserved);

    [DllImport(DLL_NAME)]
    public static extern void OleUninitialize();
}

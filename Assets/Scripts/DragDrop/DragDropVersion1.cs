using System;
using UnityEngine;

public static class DragDropVersion1
{
    private static DropTarget s_DropTarget = null;

    public static void Initialize(IntPtr hWnd)
    {
        s_DropTarget = new DropTarget(hWnd);
        s_DropTarget.DragEnter += DragDropEventHandlerSample.DragEnter;
        s_DropTarget.DragLeave += DragDropEventHandlerSample.DragLeave;
        s_DropTarget.DragDrop += DragDropEventHandlerSample.DragDrop;
        s_DropTarget.DragOver += DragDropEventHandlerSample.DragOver;

        // https://learn.microsoft.com/ru-ru/windows/win32/com/com-error-codes-1
        const uint DRAGDROP_E_INVALIDHWND = 0x80040102;

        uint result = 0;

        Debug.Log("OleInitialize");
        result = Ole32.OleInitialize(IntPtr.Zero);
        Debug.Log(result.ToString("X"));
        // S_FALSE 0x00000001
        // RPC_E_CHANGED_MODE 0x80010106

        result = Ole32.OleInitialize(IntPtr.Zero);
        Debug.Log(result.ToString("X"));

        Debug.Log("RegisterDragDrop");
        result = Ole32.RegisterDragDrop(s_DropTarget.Handle, s_DropTarget);
        Debug.Log(result.ToString("X"));
        // S_OK 0x00000000

        if (result == DRAGDROP_E_INVALIDHWND)
        {
            Debug.Log("DRAGDROP_E_INVALIDHWND");
        }
    }

    public static void Unitialize()
    {
        var result = Ole32.RevokeDragDrop(s_DropTarget.Handle);
        Debug.Log(result.ToString("X"));

        Ole32.OleUninitialize();
    }
}

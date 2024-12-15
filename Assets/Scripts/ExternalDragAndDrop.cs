using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public class ExternalDragAndDrop
{
    public const uint WM_DROPFILES = 0x0233;

    public static event Action<IntPtr, List<string>, POINT> OnDroppedFiles;

    public event Action<List<string>, POINT> DragDrop;

    private IntPtr _hWindow;

    private IntPtr _hook;

    /// <summary>
    /// Whether handled input messages should not be propagated further.
    /// </summary>
    public static bool InterceptMessages { get; set; }

    public ExternalDragAndDrop(IntPtr hWnd)
    {
        _hWindow = hWnd;
    }

    public void InstallHook()
    {
        var threadId = Kernel32.GetCurrentThreadId();
        var hModule = Kernel32.GetModuleHandle(null);
        _hook = User32.SetWindowsHookEx(User32.WH_GETMESSAGE, Callback, hModule, threadId);
        Shell32.DragAcceptFiles(_hWindow, true);

        OnDroppedFiles += ExternalDragAndDrop_OnDroppedFiles;
    }

    public void UninstallHook()
    {
        OnDroppedFiles -= ExternalDragAndDrop_OnDroppedFiles;

        User32.UnhookWindowsHookEx(_hook);
        Shell32.DragAcceptFiles(_hWindow, false);
        _hook = IntPtr.Zero;
    }

    private void ExternalDragAndDrop_OnDroppedFiles(IntPtr hwnd, List<string> files, POINT point)
    {
        if (hwnd == _hWindow)
        {
            DragDrop?.Invoke(files, point);
        }
    }

    [AOT.MonoPInvokeCallback(typeof(User32.HOOKPROC))]
    private static IntPtr Callback(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code < 0)
        {
            return User32.CallNextHookEx(IntPtr.Zero, code, wParam, ref lParam);
        }

        var obj = Marshal.PtrToStructure(lParam, typeof(MSG));
        var msg = (MSG)obj;

        // Dima: msg.message types
        // https://github.com/Bunny83/UnityWindowsFileDrag-Drop/blob/master/B83.Win32.cs#L59

        if (msg.message == WM_DROPFILES)
        {
            POINT point;
            Shell32.DragQueryPoint(msg.wParam, out point);

            // 0xFFFFFFFF as index makes the method return the number of files
            uint n = Shell32.DragQueryFile(msg.wParam, 0xFFFFFFFF, null, 0);
            var sb = new StringBuilder(1024);

            List<string> result = new List<string>();
            for (uint i = 0; i < n; i++)
            {
                int length = (int)Shell32.DragQueryFile(msg.wParam, i, sb, 1024);
                result.Add(sb.ToString(0, length));
                sb.Length = 0;
            }

            Shell32.DragFinish(msg.wParam);
            OnDroppedFiles?.Invoke(msg.hwnd, result, point);
        }

        return InterceptMessages
            ? (IntPtr)1
            : User32.CallNextHookEx(IntPtr.Zero, code, wParam, ref lParam);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public interface INativeWindowManager
{
    IReadOnlyList<WindowDescription> GetWindows();
}

public sealed class NativeWindowManagerWin32 : INativeWindowManager
{
    private static readonly int s_InitialCapacity = 16;

    private static readonly List<IntPtr> s_HwndList = new(s_InitialCapacity);
    private static readonly List<WindowDescription> s_Windows = new(s_InitialCapacity);
    private static readonly ObjectPool<WindowDescription> s_WindowPool =
        new(() => new WindowDescription());

    private static IntPtr s_CurrentWindowHandle = IntPtr.Zero;

    public static IntPtr CurrentWindowHandle => s_CurrentWindowHandle;

    public NativeWindowManagerWin32()
    {
        s_CurrentWindowHandle = User32.FindWindow("UnityWndClass", Application.productName);
    }

    public IReadOnlyList<WindowDescription> GetWindows()
    {
        s_HwndList.Clear();

        User32.EnumWindows(EnumWindowsCallback, IntPtr.Zero);

        foreach (var window in s_Windows)
        {
            s_WindowPool.Release(window);
        }

        s_Windows.Clear();

        for (int i = 0; i < s_HwndList.Count; i++)
        {
            var window = s_WindowPool.Get();

            window.Hwnd = s_HwndList[i];
            window.Title = User32.GetWindowText(window.Hwnd);
            User32.GetWindowRect(window.Hwnd, out var nativeRect);
            window.Rect = nativeRect.ToUnityRect();

            // Dima: use this for more accurate rect (but might return unexpected result)
            // https://stackoverflow.com/questions/34139450/getwindowrect-returns-a-size-including-invisible-borders
            // https://stackoverflow.com/questions/49002910/why-does-dwmgetwindowattribute-with-dwmwa-extended-frame-bounds-behave-unexpecte

            //Dwmapi.DwmGetWindowAttribute(
            //    window.Hwnd,
            //    Dwmapi.DWMWA_EXTENDED_FRAME_BOUNDS,
            //    out RECT frame,
            //    16
            //);


            s_Windows.Add(window);
        }

        return s_Windows;
    }

    [AOT.MonoPInvokeCallback(typeof(User32.WNDENUMPROC))]
    private static bool EnumWindowsCallback(IntPtr hwnd, IntPtr lParam)
    {
        if (!User32.IsWindow(hwnd))
        {
            return true;
        }

        if (hwnd == s_CurrentWindowHandle)
        {
            return true;
        }

        if (!User32.IsWindowVisible(hwnd))
        {
            return true;
        }

        if (User32.IsIconic(hwnd))
        {
            return true;
        }

        if (User32.IsZoomed(hwnd))
        {
            return true;
        }

        if (!IsAltTabWindow(hwnd))
        {
            return true;
        }

        if (!User32.GetWindowRect(hwnd, out var nativeRect))
        {
            return true;
        }

        var rect = nativeRect.ToUnityRectInt();

        if (rect.width <= 1 || rect.height <= 1)
        {
            return true;
        }

        s_HwndList.Add(hwnd);

        return true;
    }

    private static bool IsAltTabWindow(IntPtr hWnd)
    {
        var style = User32.GetWindowLong(hWnd, User32.GWL_EXSTYLE);

        if (!((style & User32.WS_DISABLED) != User32.WS_DISABLED))
        {
            return false;
        }

        if ((style & User32.WS_EX_TOOLWINDOW) != 0)
        {
            return false;
        }

        Dwmapi.DwmGetWindowAttribute(hWnd, Dwmapi.DWMWA_CLOAKED, out int cloaked, sizeof(uint));

        if (cloaked == Dwmapi.DWM_CLOAKED_SHELL)
        {
            return false;
        }

        return true;
    }
}

public sealed class NativeWindowManagerUnsupportedPlatform : INativeWindowManager
{
    private static IReadOnlyList<WindowDescription> s_List = new List<WindowDescription>();

    public IReadOnlyList<WindowDescription> GetWindows()
    {
        return s_List;
    }
}

public class WindowDescription
{
    public IntPtr Hwnd;
    public string Title;
    public Rect Rect;

    public override string ToString()
    {
        return string.Format("{0}; {1}; {2}", Hwnd, Title, Rect.ToString());
    }
}

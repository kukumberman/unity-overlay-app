using System;
using UnityEngine;

public static class ScreenUtility
{
    public static event Action OnScreenResolutionChanged;

    private static Vector2Int s_ScreenSize;

    public static void ProcessUpdate()
    {
        var width = Screen.width;
        var heigth = Screen.height;

        if (width != s_ScreenSize.x || heigth != s_ScreenSize.y)
        {
            s_ScreenSize.x = width;
            s_ScreenSize.y = heigth;

            OnScreenResolutionChanged?.Invoke();
        }
    }

    public static void AdjustWorkingAreaWin32(RectTransform rectTransform)
    {
        var hwnd = User32.FindWindow("Shell_TrayWnd", null);

        if (hwnd == IntPtr.Zero)
        {
            return;
        }

        if (!User32.GetWindowRect(hwnd, out var nativeRect))
        {
            return;
        }

        var taskbarRect = nativeRect.ToUnityRectInt();

        var rect = new RectInt
        {
            x = taskbarRect.x,
            y = 0,
            width = taskbarRect.width,
            height = taskbarRect.y
        };

        AdjustWorkingArea(rectTransform, rect, true);
    }

    public static void AdjustWorkingArea(RectTransform rectTransform)
    {
        // Dima: example
        //var rect = new RectInt(50, 50, 1280, 720);
        //AdjustWorkingArea(rectTransform, rect, true);

        AdjustWorkingArea(rectTransform, Screen.mainWindowDisplayInfo.workArea, true);
    }

    public static void AdjustWorkingArea(
        RectTransform rectTransform,
        RectInt rect,
        bool startsAtTop
    )
    {
        Vector2 anchorMin = rect.position;
        Vector2 anchorMax = rect.position + rect.size;

        var width = Screen.width;
        var height = Screen.height;

        anchorMin.x /= width;
        anchorMax.x /= width;

        anchorMin.y /= height;
        anchorMax.y /= height;

        if (startsAtTop)
        {
            anchorMin.y = 1f - anchorMin.y;
            anchorMax.y = 1f - anchorMax.y;

            var temp = anchorMin.y;
            anchorMin.y = anchorMax.y;
            anchorMax.y = temp;
        }

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
    }
}

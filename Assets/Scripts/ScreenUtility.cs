using System;
using UnityEngine;

public static class ScreenUtility
{
    public static event Action OnScreenResolutionChanged;

    private static Vector2Int s_ScreenSize;
    private static Vector2Int s_DisplaySize;

    public static void ProcessUpdate()
    {
        var width = Screen.width;
        var heigth = Screen.height;

        if (width != s_ScreenSize.x || heigth != s_ScreenSize.y)
        {
            s_ScreenSize.x = width;
            s_ScreenSize.y = heigth;

            var display = Screen.mainWindowDisplayInfo;
            s_DisplaySize.x = display.width;
            s_DisplaySize.y = display.height;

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

        var rect = new Rect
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

        var rectInt = Screen.mainWindowDisplayInfo.workArea;
        var rect = new Rect(rectInt.position, rectInt.size);
        rect = ScreenToClient(rect);
        AdjustWorkingArea(rectTransform, rect, true);
    }

    public static void AdjustWorkingArea(RectTransform rectTransform, Rect rect, bool startsAtTop)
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

    private static Rect ScreenToClient(Rect rect)
    {
        var min = ScreenToClient(rect.min);
        var max = ScreenToClient(rect.max);

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private static Vector2 ScreenToClient(Vector2 point)
    {
        var result = Vector2.zero;

        var x01 = Mathf.InverseLerp(0, s_DisplaySize.x, point.x);
        var y01 = Mathf.InverseLerp(0, s_DisplaySize.y, point.y);

        result.x = Mathf.Lerp(0, Screen.width, x01);
        result.y = Mathf.Lerp(0, Screen.height, y01);

        return result;
    }
}

using UnityEngine;

public static class NativeStructsExtensions
{
    public static Rect ToUnityRect(this RECT rect)
    {
        return new Rect
        {
            x = rect.left,
            y = rect.top,
            width = rect.right - rect.left,
            height = rect.bottom - rect.top
        };
    }

    public static RectInt ToUnityRectInt(this RECT rect)
    {
        return new RectInt
        {
            x = rect.left,
            y = rect.top,
            width = rect.right - rect.left,
            height = rect.bottom - rect.top
        };
    }
}

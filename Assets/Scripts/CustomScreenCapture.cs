using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using UnityEngine;

public static class CustomScreenCapture
{
    public static void MakeScreenshot(bool exclude)
    {
        var path = Path.Combine(Application.persistentDataPath, "CustomScreenCapture.jpg");
        Debug.Log(path);

        if (!exclude)
        {
            MakeDesktopScreenshot(path);
            return;
        }

        var hwnd = NativeWindowManagerWin32.CurrentWindowHandle;

        if (!User32.GetWindowDisplayAffinity(hwnd, out var pdwAffinity))
        {
            return;
        }

        var res1 = User32.SetWindowDisplayAffinity(hwnd, User32.WDA_EXCLUDEFROMCAPTURE);
        Debug.Log(res1);

        MakeDesktopScreenshot(path);

        var res2 = User32.SetWindowDisplayAffinity(hwnd, pdwAffinity);
        Debug.Log(res2);

        Debug.Log("CustomScreenCapture.MakeScreenshot");
    }

    private static void MakeDesktopScreenshot(string outputPath)
    {
        var rectangle = System.Windows.Forms.Screen.GetBounds(Point.Empty);

        using (var bitmap = new Bitmap(rectangle.Width, rectangle.Height))
        {
            using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(Point.Empty, Point.Empty, rectangle.Size);
            }

            bitmap.Save(outputPath, ImageFormat.Jpeg);
        }
    }
}

using System;

public class Overlay
{
    private IntPtr _hWindow;

    public Overlay(IntPtr hWnd)
    {
        _hWindow = hWnd;
    }

    public void SetClickthrough(bool clickthrough)
    {
        var exStyle = User32.GetWindowLong(_hWindow, User32.GWL_EXSTYLE);

        if (clickthrough)
        {
            exStyle |= User32.WS_EX_LAYERED;
        }
        else
        {
            exStyle &= ~User32.WS_EX_LAYERED;
        }

        User32.SetWindowLong(_hWindow, User32.GWL_EXSTYLE, exStyle);
    }

    public void VisibleInTaskbar(bool flag)
    {
        var exStyle = User32.GetWindowLong(_hWindow, User32.GWL_EXSTYLE);

        if (flag)
        {
            exStyle &= ~User32.WS_EX_TOOLWINDOW;
        }
        else
        {
            exStyle |= User32.WS_EX_TOOLWINDOW;
        }

        User32.SetWindowLong(_hWindow, User32.GWL_EXSTYLE, exStyle);
    }
}

using System;

public interface IOverlay
{
    bool IsTransparent { get; set; }
    bool IsTopmost { get; set; }
    bool IsClickthrough { get; set; }
    bool IsVisibleInTaskbar { get; set; }
}

public class OverlayWin32 : IOverlay
{
    private static readonly MARGINS s_MarginTransparent = new MARGINS
    {
        cxLeftWidth = -1,
        cxRightWidth = 0,
        cyBottomHeight = 0,
        cyTopHeight = 0,
    };

    private static readonly MARGINS s_MarginsOpaque = new MARGINS
    {
        cxLeftWidth = 0,
        cxRightWidth = 0,
        cyBottomHeight = 0,
        cyTopHeight = 0,
    };

    private readonly IntPtr _hWindow;

    private bool _isTransparent = false;

    public OverlayWin32(IntPtr hWnd)
    {
        _hWindow = hWnd;
    }

    bool IOverlay.IsTransparent
    {
        get => _isTransparent;
        set
        {
            if (!RequireUpdate((this as IOverlay).IsTransparent, value))
            {
                return;
            }

            var margins = value ? s_MarginTransparent : s_MarginsOpaque;
            var status = Dwmapi.DwmExtendFrameIntoClientArea(_hWindow, ref margins);
            if (status == 0)
            {
                _isTransparent = value;
            }
        }
    }

    bool IOverlay.IsTopmost
    {
        get
        {
            var exStyle = GetExtendedStyle();
            return (exStyle & User32.WS_EX_TOPMOST) != 0;
        }
        set
        {
            if (!RequireUpdate((this as IOverlay).IsTopmost, value))
            {
                return;
            }

            var hwnd = value ? User32.HWND_TOPMOST : User32.HWND_NOTOPMOST;
            User32.SetWindowPos(_hWindow, new IntPtr(hwnd), 0, 0, 0, 0, 0);
        }
    }

    bool IOverlay.IsClickthrough
    {
        get
        {
            var exStyle = GetExtendedStyle();

            var layered = (exStyle & User32.WS_EX_LAYERED) != 0;
            var transparent = (exStyle & User32.WS_EX_TRANSPARENT) != 0;

            return layered && transparent;
        }
        set
        {
            if (!RequireUpdate((this as IOverlay).IsClickthrough, value))
            {
                return;
            }

            var exStyle = GetExtendedStyle();

            if (value)
            {
                exStyle |= User32.WS_EX_LAYERED;
                exStyle |= User32.WS_EX_TRANSPARENT;
            }
            else
            {
                exStyle &= ~User32.WS_EX_LAYERED;
                exStyle &= ~User32.WS_EX_TRANSPARENT;
            }

            SetExtendedStyle(exStyle);
        }
    }

    bool IOverlay.IsVisibleInTaskbar
    {
        get
        {
            var exStyle = GetExtendedStyle();

            var flag = (exStyle & User32.WS_EX_TOOLWINDOW) != 0;

            return flag;
        }
        set
        {
            if (!RequireUpdate((this as IOverlay).IsVisibleInTaskbar, value))
            {
                return;
            }

            var exStyle = GetExtendedStyle();

            if (value)
            {
                exStyle &= ~User32.WS_EX_TOOLWINDOW;
            }
            else
            {
                exStyle |= User32.WS_EX_TOOLWINDOW;
            }

            SetExtendedStyle(exStyle);
        }
    }

    private int GetExtendedStyle()
    {
        return User32.GetWindowLong(_hWindow, User32.GWL_EXSTYLE);
    }

    private void SetExtendedStyle(int exStyle)
    {
        User32.SetWindowLong(_hWindow, User32.GWL_EXSTYLE, exStyle);
    }

    private static bool RequireUpdate(bool current, bool next)
    {
        if (current && next)
        {
            return false;
        }

        if (!current && !next)
        {
            return false;
        }

        return true;
    }
}

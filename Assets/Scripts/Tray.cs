using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using UnityEngine;
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;

public class Tray : IDisposable
{
    public static Font s_Font = new Font("Segoe UI", 9, FontStyle.Regular, GraphicsUnit.Point);

    private IntPtr _hwnd;

    private NotifyIcon _notifyIcon;
    private ContextMenuStrip _contextMenu;

    public struct MenuItem
    {
        public string buttonText;
        public EventHandler callback;
        public bool separator;

        public MenuItem(string text, EventHandler e)
        {
            buttonText = text;
            callback = e;
            separator = false;
        }

        public MenuItem(string text, Action action)
        {
            buttonText = text;
            callback = (object sender, EventArgs e) => action();
            separator = false;
        }
    }

    public Tray(IntPtr hWnd)
    {
        _hwnd = hWnd;
    }

    public void InitTray(string iconText, Texture2D iconTexture)
    {
        var icon =
            iconTexture != null && iconTexture.isReadable
                ? CustomTrayIconFromTexture2D(iconTexture)
                : GetPlaceholderIcon();

        _contextMenu = new ContextMenuStrip();
        _contextMenu.AutoSize = true;
        _contextMenu.Font = s_Font;
        _contextMenu.ShowItemToolTips = true;

        _notifyIcon = new NotifyIcon();
        _notifyIcon.Text = iconText;
        _notifyIcon.Icon = icon;
        _notifyIcon.ContextMenuStrip = _contextMenu;
        _notifyIcon.MouseDoubleClick += NotifyIcon_MouseDoubleClick;
        _notifyIcon.Visible = true;
    }

    public void SetupItems(ToolStripItem[] items)
    {
        _contextMenu.SuspendLayout();

        _contextMenu.Items.Clear();
        _contextMenu.Items.AddRange(items);
        _contextMenu.AutoSize = true;

        _contextMenu.ResumeLayout(false);
    }

    public void TriggerBalloonTip(string title, string content, int timeout = 1000)
    {
        _notifyIcon.ShowBalloonTip(timeout, title, content, ToolTipIcon.Info);
    }

    public void Show() => _notifyIcon.Visible = true;

    public void Hide() => _notifyIcon.Visible = false;

    private void NotifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Debug.Log("NotifyIcon_MouseDoubleClick");
        }
    }

    public void Dispose()
    {
        if (_notifyIcon != null)
        {
            _notifyIcon.MouseDoubleClick -= NotifyIcon_MouseDoubleClick;
            _notifyIcon.Dispose();
        }

        if (_contextMenu != null)
        {
            _contextMenu.Dispose();
        }

        _hwnd = IntPtr.Zero;
    }

    private static Icon GetPlaceholderIcon()
    {
        var size = 64;
        return new Icon(SystemIcons.Information, size, size);
    }

    private static Icon CustomTrayIconFromTexture2D(
        Texture2D texture,
        int width = 64,
        int height = 64
    )
    {
        var byteArray = texture.EncodeToPNG();
        using (MemoryStream ms = new MemoryStream(byteArray))
        {
            Image returnImage = Image.FromStream(ms);
            ms.Flush();

            Bitmap bt = new Bitmap(returnImage);
            Bitmap fitSizeBt = new Bitmap(bt, width, height);
            return Icon.FromHandle(fitSizeBt.GetHicon());
        }
    }
}

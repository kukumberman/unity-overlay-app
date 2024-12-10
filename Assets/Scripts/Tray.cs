using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using UnityEngine;

public class Tray : IDisposable
{
    private IntPtr _hwnd;

    private NotifyIcon _notifyIcon;
    private ContextMenuStrip _contextMenu;
    private ToolStripItem[] _menuItems;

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

    public void InitTray(string iconText, Texture2D iconTexture, MenuItem[] menuButtons)
    {
        var icon =
            iconTexture != null && iconTexture.isReadable
                ? CustomTrayIconFromTexture2D(iconTexture)
                : GetPlaceholderIcon();

        _contextMenu = new ContextMenuStrip();

        _notifyIcon = new NotifyIcon();
        _notifyIcon.Text = iconText;
        _notifyIcon.Icon = icon;
        _notifyIcon.ContextMenuStrip = _contextMenu;
        _notifyIcon.MouseDoubleClick += NotifyIcon_MouseDoubleClick;
        _notifyIcon.Visible = true;

        _contextMenu.SuspendLayout();

        if (menuButtons != null)
        {
            _menuItems = new ToolStripItem[menuButtons.Length];

            for (int i = 0; i < _menuItems.Length; i++)
            {
                if (menuButtons[i].separator)
                {
                    _menuItems[i] = new ToolStripSeparator();
                    continue;
                }

                var item = new ToolStripMenuItem();

                item.AutoSize = true;
                item.Text = menuButtons[i].buttonText;
                item.Click += menuButtons[i].callback;

                _menuItems[i] = item;
            }
        }

        if (_menuItems != null)
        {
            _contextMenu.Items.AddRange(_menuItems);
            _contextMenu.AutoSize = true;
        }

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

        if (_menuItems != null)
        {
            foreach (var item in _menuItems)
            {
                item.Dispose();
            }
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

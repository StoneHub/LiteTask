using System;
using System.Runtime.InteropServices;
using LiteTask.Win32;

namespace LiteTask.Services;

/// <summary>
/// Manages the system tray icon using Win32 APIs.
/// </summary>
public class TrayService : IDisposable
{
    private readonly IntPtr _hwnd;
    private const uint IconId = 1001;
    private bool _isIconAdded;

    public TrayService(IntPtr hwnd)
    {
        _hwnd = hwnd;
    }

    /// <summary>
    /// Adds or updates the tray icon.
    /// </summary>
    public void Initialize()
    {
        if (_isIconAdded) return;

        var nid = new NativeMethods.NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.NOTIFYICONDATA)),
            hWnd = _hwnd,
            uID = IconId,
            uFlags = NativeMethods.NIF_ICON | NativeMethods.NIF_TIP | NativeMethods.NIF_MESSAGE,
            uCallbackMessage = NativeMethods.WM_TRAYICON,
            hIcon = NativeMethods.LoadIcon(IntPtr.Zero, NativeMethods.IDI_APPLICATION),
            szTip = "LiteTask - RAM Monitor"
        };

        if (NativeMethods.Shell_NotifyIcon(NativeMethods.NIM_ADD, ref nid))
        {
            _isIconAdded = true;
            nid.uVersion = 4; // NOTIFYICON_VERSION_4
            NativeMethods.Shell_NotifyIcon(NativeMethods.NIM_SETVERSION, ref nid);
        }
    }

    /// <summary>
    /// Removes the tray icon.
    /// </summary>
    public void RemoveIcon()
    {
        if (!_isIconAdded) return;

        var nid = new NativeMethods.NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.NOTIFYICONDATA)),
            hWnd = _hwnd,
            uID = IconId
        };

        NativeMethods.Shell_NotifyIcon(NativeMethods.NIM_DELETE, ref nid);
        _isIconAdded = false;
    }

    /// <summary>
    /// Updates the tooltip text.
    /// </summary>
    public void UpdateTooltip(string text)
    {
        if (!_isIconAdded) return;

        var nid = new NativeMethods.NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.NOTIFYICONDATA)),
            hWnd = _hwnd,
            uID = IconId,
            uFlags = NativeMethods.NIF_TIP,
            szTip = text.Length > 127 ? text.Substring(0, 127) : text
        };

        NativeMethods.Shell_NotifyIcon(NativeMethods.NIM_MODIFY, ref nid);
    }

    public void Dispose()
    {
        RemoveIcon();
        GC.SuppressFinalize(this);
    }
}

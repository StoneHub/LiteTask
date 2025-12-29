using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Runtime.InteropServices;
using Windows.UI;
using LiteTask.ViewModels;
using LiteTask.Models;
using LiteTask.Services;
using LiteTask.Win32;

namespace LiteTask;

/// <summary>
/// Main overlay window for LiteTask.
/// Configured as borderless, always-on-top, with adjustable opacity.
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; }
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;

    private AppWindow? _appWindow;
    private IntPtr _hwnd;

    private TrayService? _trayService;

    public MainWindow(MainViewModel viewModel, AppSettings settings, SettingsService settingsService)
    {
        ViewModel = viewModel;
        _settings = settings;
        _settingsService = settingsService;

        this.InitializeComponent();

        // Setup window
        InitializeWindow();

        // Verify we have a valid HWND before initializing tray service
        if (_hwnd != IntPtr.Zero)
        {
            _trayService = new TrayService(_hwnd);
            _trayService.Initialize();
        }

        // Start monitoring
        ViewModel.StartMonitoring();

        // Save settings on close
        this.Closed += OnWindowClosed;
    }

    private void InitializeWindow()
    {
        // Get HWND
        _hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);

        // Get AppWindow for modern APIs
        var windowId = Win32Interop.GetWindowIdFromWindow(_hwnd);
        _appWindow = AppWindow.GetFromWindowId(windowId);

        if (_appWindow != null)
        {
            // Set title
            _appWindow.Title = "LiteTask - RAM Monitor";

            // Restore position and size from settings
            _appWindow.MoveAndResize(new Windows.Graphics.RectInt32
            {
                X = _settings.WindowX,
                Y = _settings.WindowY,
                Width = _settings.WindowWidth,
                Height = _settings.WindowHeight
            });

            // Make window borderless (custom title bar)
            _appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
            _appWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Collapsed;

            // Enable custom title bar for movement
            // Using the modern API for WinUI 3
            this.ExtendsContentIntoTitleBar = true;
            this.SetTitleBar(AppTitleBar);

            // Set always-on-top
            SetAlwaysOnTop(true);

            // Subclass window to handle Tray messages
            SubclassForTray();
        }

        // Set window opacity
        SetWindowOpacity(_settings.WindowOpacity);
    }

    private NativeMethods.WindowProc? _newWndProc;
    private IntPtr _oldWndProc = IntPtr.Zero;

    private void SubclassForTray()
    {
        _newWndProc = new NativeMethods.WindowProc(WndProc);
        _oldWndProc = NativeMethods.SetWindowLongPtr(_hwnd, NativeMethods.GWL_WNDPROC, Marshal.GetFunctionPointerForDelegate(_newWndProc));
    }

    private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == NativeMethods.WM_TRAYICON)
        {
            // Check for mouse click on tray icon (usually in LOWORD of lParam)
            // LParam low word is the message (e.g., WM_LBUTTONUP)
            uint trayMsg = (uint)((long)lParam & 0xFFFF);
            if (trayMsg == 0x0202) // WM_LBUTTONUP
            {
                ShowApp();
            }
        }
        return NativeMethods.CallWindowProc(_oldWndProc, hWnd, msg, wParam, lParam);
    }

    private void ShowApp()
    {
        if (_appWindow != null)
        {
            _appWindow.Show();
            NativeMethods.SetForegroundWindow(_hwnd);
        }
    }

    private void HideApp()
    {
        _appWindow?.Hide();
    }

    /// <summary>
    /// Sets the window to always-on-top mode using Win32 SetWindowPos.
    /// </summary>
    private void SetAlwaysOnTop(bool enabled)
    {
        IntPtr hwndInsertAfter = enabled ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_NOTOPMOST;
        NativeMethods.SetWindowPos(
            _hwnd,
            hwndInsertAfter,
            0, 0, 0, 0,
            NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
    }

    /// <summary>
    /// Sets window opacity (0.0 to 1.0).
    /// Note: WinUI 3 doesn't have direct opacity control, so we use backdrop effects.
    /// For true opacity, we'd need to use DWM APIs or composition effects.
    /// </summary>
    private void SetWindowOpacity(double opacity)
    {
        // For WinUI 3, we can use SystemBackdrop with DesktopAcrylicController
        // or MicaController for transparency effects.
        // For now, we'll just set the root element's opacity as a simple approach.
        if (this.Content is FrameworkElement root)
        {
            root.Opacity = opacity;
        }
    }

    /// <summary>
    /// Saves window position and size when closing.
    /// </summary>
    private void OnWindowClosed(object sender, WindowEventArgs args)
    {
        // Remove tray icon
        _trayService?.Dispose();

        // Stop monitoring
        ViewModel.StopMonitoring();

        // Save current window position and size
        if (_appWindow != null)
        {
            var pos = _appWindow.Position;
            var size = _appWindow.Size;

            _settings.WindowX = pos.X;
            _settings.WindowY = pos.Y;
            _settings.WindowWidth = size.Width;
            _settings.WindowHeight = size.Height;

            _settingsService.SaveSettings(_settings);
        }
    }

    #region Event Handlers

    /// <summary>
    /// Handles the minimize button click event.
    /// </summary>
    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        HideApp();
    }

    /// <summary>
    /// Handles the kill button click event.
    /// </summary>
    private async void KillButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Microsoft.UI.Xaml.Controls.Button button && button.Tag is ProcessInfo process)
        {
            await ViewModel.KillProcessCommand.ExecuteAsync(process);
        }
    }

    #endregion
}

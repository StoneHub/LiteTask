using Microsoft.UI.Xaml;
using LiteTask.Services;
using LiteTask.ViewModels;
using LiteTask.Models;
using Microsoft.UI.Dispatching;

namespace LiteTask;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : Application
{
    private Window? _mainWindow;

    // Services (simple manual DI for this small app)
    private AppSettings? _settings;
    private SettingsService? _settingsService;
    private GhostDetectorService? _ghostDetector;
    private MemoryInfoService? _memoryInfo;
    private ProcessMonitorService? _processMonitor;
    private ProcessFilterService? _processFilter;
    private ProcessKillerService? _processKiller;
    private MainViewModel? _viewModel;

    public App()
    {
        this.InitializeComponent();
    }

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        // Initialize services
        _settingsService = new SettingsService();
        _settings = _settingsService.LoadSettings();

        _ghostDetector = new GhostDetectorService();
        _memoryInfo = new MemoryInfoService();
        _processMonitor = new ProcessMonitorService(_ghostDetector, _memoryInfo);
        _processFilter = new ProcessFilterService(_settings);
        _processKiller = new ProcessKillerService(_processFilter);

        // Create ViewModel
        var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        _viewModel = new MainViewModel(
            _processMonitor,
            _processFilter,
            _processKiller,
            _memoryInfo,
            _settings,
            dispatcherQueue);

        // Create main window
        _mainWindow = new MainWindow(_viewModel, _settings, _settingsService);
        _mainWindow.Activate();
    }
}

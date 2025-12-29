using System.Collections.Generic;

namespace LiteTask.Models;

/// <summary>
/// Application configuration settings loaded from settings.json.
/// </summary>
public class AppSettings
{
    /// <summary>
    /// Polling interval in milliseconds (default: 2000ms = 2 seconds).
    /// </summary>
    public int PollingIntervalMs { get; set; } = 2000;

    /// <summary>
    /// Minimum RAM usage in MB for a process to be considered a "ghost" (default: 30 MB).
    /// </summary>
    public double GhostThresholdMB { get; set; } = 30.0;

    /// <summary>
    /// Maximum number of processes to display in the list (default: 10).
    /// </summary>
    public int MaxProcessCount { get; set; } = 10;

    /// <summary>
    /// Window opacity (0.0 to 1.0, default: 0.85).
    /// </summary>
    public double WindowOpacity { get; set; } = 0.85;

    /// <summary>
    /// Process names to always hide (case-insensitive).
    /// </summary>
    public List<string> HiddenProcesses { get; set; } = new()
    {
        // Windows system critical processes
        "svchost",
        "System",
        "Idle",
        "Registry",
        "smss",
        "csrss",
        "wininit",
        "services",
        "lsass",
        "winlogon",
        "dwm",
        "fontdrvhost",
        "WUDFHost",
        "conhost",
        "dllhost",
        "RuntimeBroker",
        "sihost",
        "taskhostw",
        "explorer",  // Windows Explorer - usually don't want to kill
        "SearchHost",
        "StartMenuExperienceHost",
        "ShellExperienceHost",
        "TextInputHost",
        "ApplicationFrameHost",
        // Windows security/system
        "MsMpEng",  // Windows Defender
        "SgrmBroker",
        "SecurityHealthService",
        "NisSrv",
        // Drivers and low-level
        "audiodg",
        "spoolsv",
        // This app itself
        "LiteTask"
    };

    /// <summary>
    /// Process names to always watch closely (highlighted in UI).
    /// </summary>
    public List<string> WatchedProcesses { get; set; } = new()
    {
        "Claude",
        "ChatGPT",
        "chrome",
        "msedge",
        "firefox",
        "AndroidStudio",
        "java",  // Android Studio helpers
        "studio64",
        "iCUE",
        "CorsairService",
        "Code",  // VS Code
        "devenv",  // Visual Studio
    };

    /// <summary>
    /// Microsoft-signed processes that require extra confirmation before killing.
    /// This is a secondary safety check beyond hiding.
    /// </summary>
    public List<string> ProtectedProcesses { get; set; } = new()
    {
        "svchost",
        "System",
        "csrss",
        "lsass",
        "services",
        "winlogon",
        "smss",
        "dwm"
    };

    /// <summary>
    /// Last window position X (persisted).
    /// </summary>
    public int WindowX { get; set; } = 100;

    /// <summary>
    /// Last window position Y (persisted).
    /// </summary>
    public int WindowY { get; set; } = 100;

    /// <summary>
    /// Last window width (persisted).
    /// </summary>
    public int WindowWidth { get; set; } = 400;

    /// <summary>
    /// Last window height (persisted).
    /// </summary>
    public int WindowHeight { get; set; } = 500;
}

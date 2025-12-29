using System;

namespace LiteTask.Models;

/// <summary>
/// Represents a monitored process with memory and ghost status information.
/// </summary>
public class ProcessInfo
{
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public long WorkingSetBytes { get; set; }
    public long PrivateMemoryBytes { get; set; }
    public bool IsGhost { get; set; }
    public bool IsCritical { get; set; }
    public DateTime LastUpdated { get; set; }

    /// <summary>
    /// Gets working set size in megabytes for display.
    /// </summary>
    public double WorkingSetMB => WorkingSetBytes / 1024.0 / 1024.0;

    /// <summary>
    /// Gets private memory size in megabytes for display.
    /// </summary>
    public double PrivateMemoryMB => PrivateMemoryBytes / 1024.0 / 1024.0;

    /// <summary>
    /// Display-friendly process name (truncated if needed).
    /// </summary>
    public string DisplayName
    {
        get
        {
            const int maxLength = 25;
            return ProcessName.Length > maxLength
                ? ProcessName.Substring(0, maxLength - 3) + "..."
                : ProcessName;
        }
    }

    /// <summary>
    /// Tag for UI display (GHOST, CRITICAL, USER).
    /// </summary>
    public string Tag
    {
        get
        {
            if (IsGhost) return "GHOST";
            if (IsCritical) return "CRITICAL";
            return "USER";
        }
    }
}

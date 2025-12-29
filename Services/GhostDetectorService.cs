using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using LiteTask.Win32;

namespace LiteTask.Services;

/// <summary>
/// Detects "ghost" processes: processes that have no visible windows but are still running.
/// Uses Win32 EnumWindows to check if a process has any application windows.
/// </summary>
public class GhostDetectorService
{
    private readonly Dictionary<int, bool> _processWindowCache = new();
    private DateTime _lastCacheRefresh = DateTime.MinValue;
    private readonly TimeSpan _cacheLifetime = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Checks if a process is a "ghost" (no visible windows).
    /// </summary>
    /// <param name="processId">The process ID to check.</param>
    /// <param name="memoryMB">Current memory usage in MB (used for threshold check).</param>
    /// <param name="thresholdMB">Minimum memory to be considered a ghost.</param>
    /// <returns>True if the process has no visible windows and exceeds the memory threshold.</returns>
    public bool IsGhost(int processId, double memoryMB, double thresholdMB)
    {
        // Must exceed memory threshold to be considered a ghost
        if (memoryMB < thresholdMB)
            return false;

        // Check if process has any visible windows
        bool hasVisibleWindow = HasVisibleWindow(processId);

        return !hasVisibleWindow;
    }

    /// <summary>
    /// Checks if a process has at least one visible application window.
    /// Results are cached for performance.
    /// </summary>
    private bool HasVisibleWindow(int processId)
    {
        RefreshCacheIfNeeded();

        if (_processWindowCache.TryGetValue(processId, out bool cached))
            return cached;

        bool result = CheckProcessWindows(processId);
        _processWindowCache[processId] = result;
        return result;
    }

    /// <summary>
    /// Refreshes the window cache periodically to avoid stale data.
    /// </summary>
    private void RefreshCacheIfNeeded()
    {
        if (DateTime.UtcNow - _lastCacheRefresh > _cacheLifetime)
        {
            _processWindowCache.Clear();
            _lastCacheRefresh = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Enumerates all windows and checks if any belong to the given process.
    /// </summary>
    private bool CheckProcessWindows(int targetProcessId)
    {
        bool foundWindow = false;

        try
        {
            NativeMethods.EnumWindows((hWnd, lParam) =>
            {
                // Get the process ID for this window
                NativeMethods.GetWindowThreadProcessId(hWnd, out uint windowProcessId);

                // If it matches our target process
                if (windowProcessId == targetProcessId)
                {
                    // Check if it's a valid application window
                    if (NativeMethods.IsApplicationWindow(hWnd))
                    {
                        foundWindow = true;
                        return false; // Stop enumeration
                    }
                }

                return true; // Continue enumeration
            }, IntPtr.Zero);
        }
        catch (Exception ex)
        {
            // If enumeration fails, assume it has a window (safer default)
            System.Diagnostics.Debug.WriteLine($"EnumWindows failed for PID {targetProcessId}: {ex.Message}");
            return true;
        }

        return foundWindow;
    }

    /// <summary>
    /// Clears the cache. Useful when you want to force a refresh.
    /// </summary>
    public void ClearCache()
    {
        _processWindowCache.Clear();
        _lastCacheRefresh = DateTime.MinValue;
    }
}

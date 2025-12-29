using System;
using System.Linq;
using LiteTask.Models;

namespace LiteTask.Services;

/// <summary>
/// Filters processes based on AppSettings rules.
/// Decides which processes to show, hide, or mark as critical.
/// </summary>
public class ProcessFilterService
{
    private readonly AppSettings _settings;

    public ProcessFilterService(AppSettings settings)
    {
        _settings = settings;
    }

    /// <summary>
    /// Checks if a process should be displayed based on filter rules.
    /// </summary>
    public bool ShouldShow(ProcessInfo process)
    {
        // Check if it's in the hidden list (case-insensitive)
        bool isHidden = _settings.HiddenProcesses.Any(
            hidden => string.Equals(hidden, process.ProcessName, StringComparison.OrdinalIgnoreCase));

        return !isHidden;
    }

    /// <summary>
    /// Checks if a process is critical/protected.
    /// </summary>
    public bool IsCritical(ProcessInfo process)
    {
        return _settings.ProtectedProcesses.Any(
            protectedProcess => string.Equals(protectedProcess, process.ProcessName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Checks if a process is watched (of special interest).
    /// </summary>
    public bool IsWatched(ProcessInfo process)
    {
        return _settings.WatchedProcesses.Any(
            watched => string.Equals(watched, process.ProcessName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Applies all filtering and tagging rules to a process.
    /// Modifies the ProcessInfo in place.
    /// </summary>
    public void ApplyFilters(ProcessInfo process)
    {
        process.IsCritical = IsCritical(process);
    }

    /// <summary>
    /// Filters and sorts a list of processes for display.
    /// </summary>
    public System.Collections.Generic.List<ProcessInfo> FilterAndSort(
        System.Collections.Generic.List<ProcessInfo> processes)
    {
        // Apply filters
        foreach (var process in processes)
        {
            ApplyFilters(process);
        }

        // Filter out hidden processes
        var filtered = processes.Where(ShouldShow).ToList();

        // Sort: Ghosts first, then watched, then by memory descending
        var sorted = filtered
            .OrderByDescending(p => p.IsGhost)
            .ThenByDescending(p => IsWatched(p))
            .ThenByDescending(p => p.WorkingSetBytes)
            .Take(_settings.MaxProcessCount)
            .ToList();

        return sorted;
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using LiteTask.Models;

namespace LiteTask.Services;

/// <summary>
/// Monitors running processes and their memory usage.
/// Polls at a configurable interval and provides filtered process lists.
/// </summary>
public class ProcessMonitorService
{
    private readonly GhostDetectorService _ghostDetector;
    private readonly MemoryInfoService _memoryInfo;

    public ProcessMonitorService(
        GhostDetectorService ghostDetector,
        MemoryInfoService memoryInfo)
    {
        _ghostDetector = ghostDetector;
        _memoryInfo = memoryInfo;
    }

    /// <summary>
    /// Gets current system memory information.
    /// </summary>
    public SystemMemoryInfo? GetSystemMemory()
    {
        return _memoryInfo.GetSystemMemoryInfo();
    }

    /// <summary>
    /// Gets all running processes with their memory information.
    /// This is the core polling method.
    /// </summary>
    /// <param name="ghostThresholdMB">Memory threshold for ghost detection.</param>
    /// <returns>List of ProcessInfo objects.</returns>
    public List<ProcessInfo> GetAllProcesses(double ghostThresholdMB)
    {
        var processList = new List<ProcessInfo>();

        try
        {
            // Get all processes
            var processes = Process.GetProcesses();

            foreach (var process in processes)
            {
                try
                {
                    // Skip processes we can't access
                    if (process.HasExited)
                        continue;

                    long workingSet = process.WorkingSet64;
                    long privateMemory = process.PrivateMemorySize64;
                    double workingSetMB = workingSet / 1024.0 / 1024.0;

                    // Check if it's a ghost process
                    bool isGhost = _ghostDetector.IsGhost(
                        process.Id,
                        workingSetMB,
                        ghostThresholdMB);

                    var processInfo = new ProcessInfo
                    {
                        ProcessId = process.Id,
                        ProcessName = process.ProcessName,
                        WorkingSetBytes = workingSet,
                        PrivateMemoryBytes = privateMemory,
                        IsGhost = isGhost,
                        IsCritical = false, // Will be set by FilterService
                        LastUpdated = DateTime.UtcNow
                    };

                    processList.Add(processInfo);
                }
                catch (Exception ex)
                {
                    // Process may have exited or we don't have access
                    // This is normal, just skip it
                    Debug.WriteLine($"Skipped process {process.Id}: {ex.Message}");
                }
                finally
                {
                    process.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error enumerating processes: {ex.Message}");
        }

        return processList;
    }

    /// <summary>
    /// Gets top N processes by memory usage, filtered and sorted.
    /// </summary>
    public List<ProcessInfo> GetTopProcesses(
        double ghostThresholdMB,
        int maxCount,
        Func<ProcessInfo, bool>? filter = null)
    {
        var allProcesses = GetAllProcesses(ghostThresholdMB);

        // Apply filter if provided
        if (filter != null)
        {
            allProcesses = allProcesses.Where(filter).ToList();
        }

        // Sort by working set descending and take top N
        return allProcesses
            .OrderByDescending(p => p.WorkingSetBytes)
            .Take(maxCount)
            .ToList();
    }
}

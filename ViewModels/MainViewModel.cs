using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiteTask.Models;
using LiteTask.Services;
using Microsoft.UI.Dispatching;

namespace LiteTask.ViewModels;

/// <summary>
/// Main ViewModel for the LiteTask window.
/// Orchestrates process monitoring, filtering, and killing.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ProcessMonitorService _processMonitor;
    private readonly ProcessFilterService _processFilter;
    private readonly ProcessKillerService _processKiller;
    private readonly MemoryInfoService _memoryInfo;
    private readonly AppSettings _settings;
    private readonly DispatcherQueue _dispatcherQueue;

    private DispatcherQueueTimer? _pollingTimer;

    [ObservableProperty]
    private string _ramSummary = "RAM: --% (-- / -- GB)";

    [ObservableProperty]
    private ObservableCollection<ProcessInfo> _processes = new();

    [ObservableProperty]
    private string? _statusMessage;

    [ObservableProperty]
    private bool _isLoading;

    public MainViewModel(
        ProcessMonitorService processMonitor,
        ProcessFilterService processFilter,
        ProcessKillerService processKiller,
        MemoryInfoService memoryInfo,
        AppSettings settings,
        DispatcherQueue dispatcherQueue)
    {
        _processMonitor = processMonitor;
        _processFilter = processFilter;
        _processKiller = processKiller;
        _memoryInfo = memoryInfo;
        _settings = settings;
        _dispatcherQueue = dispatcherQueue;
    }

    /// <summary>
    /// Starts the polling timer.
    /// </summary>
    public void StartMonitoring()
    {
        // Initial update
        _ = UpdateDataAsync();

        // Setup timer
        _pollingTimer = _dispatcherQueue.CreateTimer();
        _pollingTimer.Interval = TimeSpan.FromMilliseconds(_settings.PollingIntervalMs);
        _pollingTimer.Tick += async (s, e) => await UpdateDataAsync();
        _pollingTimer.Start();
    }

    /// <summary>
    /// Stops the polling timer.
    /// </summary>
    public void StopMonitoring()
    {
        _pollingTimer?.Stop();
        _pollingTimer = null;
    }

    /// <summary>
    /// Updates RAM summary and process list.
    /// Called by the polling timer.
    /// </summary>
    private async Task UpdateDataAsync()
    {
        if (IsLoading)
            return;

        IsLoading = true;

        try
        {
            // Run on background thread
            await Task.Run(() =>
            {
                // Get system memory
                var memInfo = _processMonitor.GetSystemMemory();
                if (memInfo != null)
                {
                    _dispatcherQueue.TryEnqueue(() =>
                    {
                        RamSummary = _memoryInfo.FormatMemoryString(memInfo);
                    });
                }

                // Get all processes
                var allProcesses = _processMonitor.GetAllProcesses(_settings.GhostThresholdMB);

                // Filter and sort
                var filtered = _processFilter.FilterAndSort(allProcesses);

                // Update UI on dispatcher thread
                _dispatcherQueue.TryEnqueue(() =>
                {
                    // Update collection efficiently
                    UpdateProcessCollection(filtered);
                });
            });
        }
        catch (Exception ex)
        {
            _dispatcherQueue.TryEnqueue(() =>
            {
                StatusMessage = $"Error: {ex.Message}";
            });
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Updates the process collection while minimizing UI churn.
    /// Tries to reuse existing items when possible.
    /// </summary>
    private void UpdateProcessCollection(System.Collections.Generic.List<ProcessInfo> newProcesses)
    {
        // 1. Remove items that are no longer present
        for (int i = Processes.Count - 1; i >= 0; i--)
        {
            var current = Processes[i];
            if (!newProcesses.Any(p => p.ProcessId == current.ProcessId))
            {
                Processes.RemoveAt(i);
            }
        }

        // 2. Update existing items or add new ones, maintaining order
        for (int i = 0; i < newProcesses.Count; i++)
        {
            var newProc = newProcesses[i];
            var existing = Processes.FirstOrDefault(p => p.ProcessId == newProc.ProcessId);

            if (existing != null)
            {
                int oldIndex = Processes.IndexOf(existing);
                
                // Move if needed
                if (oldIndex != i)
                {
                    Processes.Move(oldIndex, i);
                }

                // Check if properties changed significantly
                if (existing.WorkingSetBytes != newProc.WorkingSetBytes ||
                    existing.IsGhost != newProc.IsGhost ||
                    existing.ProcessName != newProc.ProcessName)
                {
                    // Replace to trigger UI update
                    Processes[i] = newProc;
                }
            }
            else
            {
                // Insert at correct position
                Processes.Insert(i, newProc);
            }
        }

        // 3. Remove any trailing items (shouldn't happen with step 1 logic, but for safety)
        while (Processes.Count > newProcesses.Count)
        {
            Processes.RemoveAt(Processes.Count - 1);
        }
    }

    /// <summary>
    /// Command to kill a process.
    /// </summary>
    [RelayCommand]
    private async Task KillProcessAsync(ProcessInfo? process)
    {
        if (process == null)
            return;

        // If critical, show confirmation message instead
        if (process.IsCritical)
        {
            StatusMessage = $"⚠️ {process.ProcessName} is critical. Not killed.";
            return;
        }

        StatusMessage = $"Killing {process.ProcessName}...";

        var result = await _processKiller.KillProcessAsync(process);

        if (result.Success)
        {
            StatusMessage = result.Message ?? $"Killed {process.ProcessName}";
            // Remove from list immediately
            Processes.Remove(process);
        }
        else
        {
            StatusMessage = $"❌ {result.ErrorMessage}";
        }

        // Clear status message after 3 seconds
        _ = Task.Delay(3000).ContinueWith(_ =>
        {
            _dispatcherQueue.TryEnqueue(() =>
            {
                if (StatusMessage == result.Message || StatusMessage == result.ErrorMessage)
                {
                    StatusMessage = null;
                }
            });
        });
    }

    /// <summary>
    /// Command to refresh data manually.
    /// </summary>
    [RelayCommand]
    private async Task RefreshAsync()
    {
        await UpdateDataAsync();
    }
}

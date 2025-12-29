using System;
using System.Diagnostics;
using System.Threading.Tasks;
using LiteTask.Models;

namespace LiteTask.Services;

/// <summary>
/// Handles safe process termination with appropriate checks.
/// </summary>
public class ProcessKillerService
{
    private readonly ProcessFilterService _filterService;

    public ProcessKillerService(ProcessFilterService filterService)
    {
        _filterService = filterService;
    }

    /// <summary>
    /// Attempts to kill a process safely.
    /// Returns a result indicating success or failure reason.
    /// </summary>
    public async Task<KillResult> KillProcessAsync(ProcessInfo processInfo, bool forceCritical = false)
    {
        // Check if it's critical and we're not forcing
        if (processInfo.IsCritical && !forceCritical)
        {
            return new KillResult
            {
                Success = false,
                ErrorMessage = $"{processInfo.ProcessName} is a critical process. Cannot kill without confirmation."
            };
        }

        try
        {
            var process = Process.GetProcessById(processInfo.ProcessId);

            // Try graceful close first if it has a main window
            bool closedGracefully = false;
            if (process.MainWindowHandle != IntPtr.Zero)
            {
                closedGracefully = process.CloseMainWindow();
                if (closedGracefully)
                {
                    // Give it 2 seconds to close
                    await Task.Delay(2000);

                    // Check if it actually closed
                    try
                    {
                        if (process.HasExited)
                        {
                            return new KillResult
                            {
                                Success = true,
                                Message = $"Closed {processInfo.ProcessName} gracefully."
                            };
                        }
                    }
                    catch
                    {
                        // Process already exited
                        return new KillResult
                        {
                            Success = true,
                            Message = $"Closed {processInfo.ProcessName} gracefully."
                        };
                    }
                }
            }

            // If graceful close didn't work or wasn't applicable, force kill
            process.Kill(entireProcessTree: true);

            return new KillResult
            {
                Success = true,
                Message = $"Killed {processInfo.ProcessName} (PID {processInfo.ProcessId})."
            };
        }
        catch (ArgumentException)
        {
            // Process doesn't exist anymore
            return new KillResult
            {
                Success = true,
                Message = $"{processInfo.ProcessName} already exited."
            };
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            // Access denied or other Win32 error
            return new KillResult
            {
                Success = false,
                ErrorMessage = $"Access denied: {ex.Message}. Try running LiteTask as administrator."
            };
        }
        catch (Exception ex)
        {
            return new KillResult
            {
                Success = false,
                ErrorMessage = $"Failed to kill {processInfo.ProcessName}: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Result of a kill operation.
    /// </summary>
    public class KillResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
    }
}

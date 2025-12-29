using System;
using LiteTask.Models;
using LiteTask.Win32;

namespace LiteTask.Services;

/// <summary>
/// Provides system-wide memory information using Win32 GlobalMemoryStatusEx.
/// This is more reliable and lower-overhead than PerformanceCounter on ARM.
/// </summary>
public class MemoryInfoService
{
    /// <summary>
    /// Gets current system memory usage information.
    /// </summary>
    /// <returns>SystemMemoryInfo with current stats, or null if retrieval fails.</returns>
    public SystemMemoryInfo? GetSystemMemoryInfo()
    {
        try
        {
            var memStatus = new NativeMethods.MEMORYSTATUSEX
            {
                dwLength = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(NativeMethods.MEMORYSTATUSEX))
            };

            if (NativeMethods.GlobalMemoryStatusEx(ref memStatus))
            {
                return new SystemMemoryInfo
                {
                    TotalMemoryBytes = (long)memStatus.ullTotalPhys,
                    AvailableMemoryBytes = (long)memStatus.ullAvailPhys
                };
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to get memory info: {ex.Message}");
        }

        return null;
    }

    /// <summary>
    /// Formats memory info as a display string: "RAM: 84% (13.4 / 16.0 GB)"
    /// </summary>
    public string FormatMemoryString(SystemMemoryInfo info)
    {
        return $"RAM: {info.UsagePercentage:F0}% ({info.UsedMemoryGB:F1} / {info.TotalMemoryGB:F1} GB)";
    }
}

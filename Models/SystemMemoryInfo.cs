namespace LiteTask.Models;

/// <summary>
/// System-wide memory information.
/// </summary>
public class SystemMemoryInfo
{
    public long TotalMemoryBytes { get; set; }
    public long AvailableMemoryBytes { get; set; }
    public long UsedMemoryBytes => TotalMemoryBytes - AvailableMemoryBytes;

    public double TotalMemoryGB => TotalMemoryBytes / 1024.0 / 1024.0 / 1024.0;
    public double UsedMemoryGB => UsedMemoryBytes / 1024.0 / 1024.0 / 1024.0;
    public double AvailableMemoryGB => AvailableMemoryBytes / 1024.0 / 1024.0 / 1024.0;

    public double UsagePercentage => TotalMemoryBytes > 0
        ? (double)UsedMemoryBytes / TotalMemoryBytes * 100.0
        : 0.0;
}

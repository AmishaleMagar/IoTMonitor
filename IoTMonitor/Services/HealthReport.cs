using System.Text;
namespace IoTMonitor;
// Builds the system health summary.
public static class HealthReport
{
    public static string Build(IReadOnlyCollection<Device> devices)
    {
        var text = new StringBuilder();
        text.AppendLine($"SYSTEM HEALTH REPORT  {DateTime.Now:yyyy-MM-dd HH:mm}");
        text.AppendLine($"Total devices: {devices.Count}");
        foreach (var status in Enum.GetValues<DeviceStatus>())
            text.AppendLine($"{status}: {devices.Count(d => d.Status == status)}");
        double percent = devices.Count == 0 ? 0
            : 100.0 * devices.Count(d => d.Status == DeviceStatus.Online) / devices.Count;
        text.AppendLine($"Health (online): {percent:F1}%");
        text.AppendLine("Devices needing attention:");
        foreach (var d in devices.Where(d => d.Status != DeviceStatus.Online))
            text.AppendLine($"  {d.Id} {d.Name} ({d.Status}): {d.HealthAdvice()}");
        return text.ToString();
    }
}
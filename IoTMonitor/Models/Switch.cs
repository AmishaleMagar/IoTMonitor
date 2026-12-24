namespace IoTMonitor;
// A child of Device.
public class Switch : Device
{
    public Switch(string id, string name, string ipAddress, DeviceStatus status = DeviceStatus.Offline)
        : base(id, name, ipAddress, status) { }
    public override string HealthAdvice() => "Check port lights and cabling.";
}
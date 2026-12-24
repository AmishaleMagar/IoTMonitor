namespace IoTMonitor;

// A child of Device.
public class Router : Device
{
    public Router(string id, string name, string ipAddress, DeviceStatus status = DeviceStatus.Offline)
        : base(id, name, ipAddress, status) { }
    public override string HealthAdvice() => "Check the uplink and restart the router.";
}

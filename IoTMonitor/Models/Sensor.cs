namespace IoTMonitor;
// A child of Device.
public class Sensor : Device
{
    public Sensor(string id, string name, string ipAddress, DeviceStatus status = DeviceStatus.Offline)
        : base(id, name, ipAddress, status) { }
    public override string HealthAdvice() => "Check the battery and signal.";
}
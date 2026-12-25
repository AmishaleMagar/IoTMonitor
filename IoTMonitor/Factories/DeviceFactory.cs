namespace IoTMonitor;
// Factory pattern: the only place that decides which subclass to create.
public static class DeviceFactory
{
    public static Device Create(string type, string id, string name, string ip) =>
        type.Trim().ToLowerInvariant() switch
        {
            "router" => new Router(id, name, ip),
            "switch" => new Switch(id, name, ip),
            "sensor" => new Sensor(id, name, ip),
            _ => throw new ArgumentException("Type must be router, switch or sensor.")
        };
}

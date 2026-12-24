using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net;
using System.Text.Json.Serialization;

namespace IoTMonitor;

// Base class. The attributes let JSON remember which subclass each record is.
[JsonDerivedType(typeof(Router), "Router")]
[JsonDerivedType(typeof(Switch), "Switch")]
[JsonDerivedType(typeof(Sensor), "Sensor")]
public abstract class Device
{
    public string Id { get; }
    public string Name { get; private set; } = "";
    public string IpAddress { get; private set; } = "";
    public DeviceStatus Status { get; set; }

    protected Device(string id, string name, string ipAddress, DeviceStatus status)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("ID is required.");
        Id = id.Trim().ToUpperInvariant();
        Update(name, ipAddress);
        Status = status;
    }

    // Validates both values BEFORE changing anything (encapsulation).
    public void Update(string name, string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
        // Require four parts, because IPAddress.TryParse also accepts "5".
        if (ipAddress is null || ipAddress.Split('.').Length != 4 || !IPAddress.TryParse(ipAddress, out _))
            throw new ArgumentException("Enter a valid IPv4 address, e.g. 192.168.1.10");
        Name = name.Trim();
        IpAddress = ipAddress;
    }

    // Polymorphism: each subclass gives its own advice.
    public abstract string HealthAdvice();

    public override string ToString() =>
        $"{Id,-8} {GetType().Name,-7} {Name,-18} {IpAddress,-16} {Status}";
}

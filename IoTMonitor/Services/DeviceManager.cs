namespace IoTMonitor;
// Holds all devices and enforces the rules.
public class DeviceManager
{
    // Generic collection: fast lookup by ID and no duplicate keys.
    private readonly Dictionary<string, Device> _devices = new(StringComparer.OrdinalIgnoreCase);
    // Observer pattern: listeners (the logger) are told when something happens.
    public event Action<string>? Changed;
    public IReadOnlyCollection<Device> Devices => _devices.Values;
    public void Add(Device device)
    {
        if (!_devices.TryAdd(device.Id, device))
            throw new InvalidOperationException($"ID {device.Id} already exists.");
        if (_devices.Values.Any(d => d != device && d.IpAddress == device.IpAddress))
        {
            _devices.Remove(device.Id);
            throw new InvalidOperationException($"IP {device.IpAddress} is already in use.");
        }
        Changed?.Invoke($"Added {device.Id}");
    }
    public Device Get(string id) =>
        _devices.TryGetValue(id.Trim(), out var device)
            ? device
            : throw new KeyNotFoundException($"No device with ID {id}.");
    public void Update(string id, string name, string ip)
    {
        var device = Get(id);
        if (_devices.Values.Any(d => d != device && d.IpAddress == ip))
            throw new InvalidOperationException($"IP {ip} is already in use.");
        device.Update(name, ip);
        Changed?.Invoke($"Updated {device.Id}");
    }
    public void SetStatus(string id, DeviceStatus status)
    {
        var device = Get(id);
        device.Status = status;
        Changed?.Invoke($"{device.Id} status set to {status}");
    }
}

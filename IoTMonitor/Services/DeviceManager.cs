namespace IoTMonitor;

// Holds all devices and enforces the rules.
public class DeviceManager
{
    private readonly Dictionary<string, Device> _devices = new(StringComparer.OrdinalIgnoreCase);

    public event Action<string>? Changed;

    public IReadOnlyCollection<Device> Devices => _devices.Values;

    // Duplicate checks. "ownId" lets a device keep its own name or IP on update.
    public void CheckId(string id)
    {
        if (_devices.ContainsKey(id.Trim()))
            throw new InvalidOperationException($"ID {id.Trim()} already exists.");
    }

    public void CheckName(string name, string? ownId = null)
    {
        if (_devices.Values.Any(d => d.Id != ownId &&
            d.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Name {name.Trim()} already exists.");
    }

    public void CheckIp(string ip, string? ownId = null)
    {
        if (_devices.Values.Any(d => d.Id != ownId && d.IpAddress == ip.Trim()))
            throw new InvalidOperationException($"IP {ip.Trim()} is already in use.");
    }

    public void Add(Device device)
    {
        CheckId(device.Id);
        CheckName(device.Name);
        CheckIp(device.IpAddress);
        _devices.Add(device.Id, device);
        Changed?.Invoke($"Added {device.Id}");
    }

    public Device Get(string id) =>
        _devices.TryGetValue(id.Trim(), out var device)
            ? device
            : throw new KeyNotFoundException($"No device with ID {id}.");

    public void Update(string id, string name, string ip)
    {
        var device = Get(id);
        CheckName(name, device.Id);
        CheckIp(ip, device.Id);
        device.Update(name, ip);
        Changed?.Invoke($"Updated {device.Id}");
    }

    public void SetStatus(string id, DeviceStatus status)
    {
        var device = Get(id);
        device.Status = status;
        Changed?.Invoke($"{device.Id} status set to {status}");
    }

    // Removes a device and records it in the log.
    public void Remove(string id)
    {
        var device = Get(id);
        _devices.Remove(device.Id);
        Changed?.Invoke($"Deleted {device.Id}");
    }
}
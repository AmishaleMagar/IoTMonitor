namespace IoTMonitor;
// Any class that can load and save devices.
public interface IDeviceRepository
{
    List<Device> Load();
    void Save(IEnumerable<Device> devices);
}
using System.Text.Json;
namespace IoTMonitor;
// Saves and loads devices as JSON.
public class JsonDeviceRepository : IDeviceRepository
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    public JsonDeviceRepository(string path) => _path = path;
    public List<Device> Load()
    {
        if (!File.Exists(_path)) return new(); // first run: no file yet
        try
        {
            var list = JsonSerializer.Deserialize<List<Device>>(File.ReadAllText(_path), Options);
            return list?.Where(d => d is not null).ToList() ?? new();
        }
         
        catch (Exception ex) when(ex is JsonException or ArgumentException or NotSupportedException)
                    {
            // Keep a copy of the bad file so the data is not overwritten.
            File.Copy(_path, _path + ".bad", true);
            Logger.Instance.Log($"Malformed data file: {ex.Message}");
            Console.WriteLine("Data file is damaged. A copy was saved with .bad on the end.");
            return new();
        }
    }
    public void Save(IEnumerable<Device> devices) =>
        File.WriteAllText(_path, JsonSerializer.Serialize(devices.ToList(), Options));
}
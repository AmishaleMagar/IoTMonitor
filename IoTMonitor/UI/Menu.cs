namespace IoTMonitor;
// Handles all console input and output.
public class Menu
{
    private readonly DeviceManager _manager = new();
    private readonly IDeviceRepository _repo = new JsonDeviceRepository("devices.json");
    public void Run()
    {
        try
        {
            foreach (var d in _repo.Load())
            {
                try { _manager.Add(d); }
                catch (InvalidOperationException ex) { Logger.Instance.Log($"Skipped record: {ex.Message}"); }
            }
        } 
        catch (Exception ex) when(ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Cannot read data file: {ex.Message}");
            Logger.Instance.Log($"Error: {ex.Message}");
            return; // stop, so existing data is not overwritten
        }
        _manager.Changed += Logger.Instance.Log; // subscribe after loading
        Logger.Instance.Log("Application started");
        while (true)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("          MANAGEMENT SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("  1. Add New Record");
            Console.WriteLine("  2. Update Record");
            Console.WriteLine("  3. Check Status");
            Console.WriteLine("  4. View All Records");
            Console.WriteLine("  5. Find Record by ID");
            Console.WriteLine("  6. Search by Name / IP");
            Console.WriteLine("  7. Sort Records");
            Console.WriteLine("  8. Generate Report");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("  0. Exit");
            Console.WriteLine("========================================");
            var choice = Ask("Enter your choice: ");
            if (choice == "0") break;
            try { 
                Handle(choice); 
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException
                or KeyNotFoundException or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Logger.Instance.Log($"Error: {ex.Message}");
            }
        }
        Logger.Instance.Log("Application closed");
    }
    private void Handle(string choice)
    {
        switch (choice)
        {
            case "1":
                var type = Ask("Type (router/switch/sensor)");

                string newId;

                // Keep asking until the user enters a unique ID.
                while (true)
                {
                    newId = Ask("Unique ID");

                    try
                    {
                        _manager.CheckId(newId);
                        break; // ID is valid, exit the loop.
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        Console.WriteLine("Please enter another ID.");
                    }
                }

                string name;

                // Keep asking until the user enters a unique name.
                while (true)
                {
                    name = Ask("Name");

                    try
                    {
                        _manager.CheckName(name);
                        break; // Name is valid, exit the loop.
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        Console.WriteLine("Please enter another name.");
                    }
                }

                var ip = Ask("IP address");

                _manager.Add(DeviceFactory.Create(type, newId, name, ip));

                Save();
                break;
            case "2":
                // Find the device first, so we can keep the value not being edited.
                var device = _manager.Get(Ask("ID"));
                var field = Ask("Edit what? (1 Name, 2 IP)").ToLower();

                if (field == "1" || field == "name")
                    _manager.Update(device.Id, Ask("New name"), device.IpAddress);
                else if (field == "2" || field == "ip")
                    _manager.Update(device.Id, device.Name, Ask("New IP"));
                else
                    throw new ArgumentException("Enter 1 (name) or 2 (IP).");

                Save();
                break;
            case "3":
                var id = Ask("ID");
                var input = Ask("Status (1 Online, 2 Offline, 3 Maintenance)");
                if (!int.TryParse(input, out int n) || n < 1 || n > 3)
                    throw new ArgumentException("Enter 1, 2 or 3.");
                _manager.SetStatus(id, (DeviceStatus)(n - 1));
                Save();
                break;
            case "4":
                Show(_manager.Devices);
                break;
            case "5":
                var sorted = new BuiltInSort().Sort(_manager.Devices, Search.CompareById);
                var found = Search.BinaryById(sorted, Ask("ID"));
                Console.WriteLine(found?.ToString() ?? "Not found.");
                break;
            case "6":
                Show(Search.Linear(_manager.Devices, Ask("Name or IP text")));
                break;
            case "7":
                Comparison<Device> compare = Ask("Sort by (1 ID, 2 Name, 3 Status)") switch
                {
                    "1" => Search.CompareById,
                    "2" => (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
                    "3" => (a, b) => a.Status.CompareTo(b.Status),
                    _ => throw new ArgumentException("Enter 1, 2 or 3.")
                };
                ISortStrategy sorter = Ask("Method (1 Insertion, 2 Built-in)") == "2"
                    ? new BuiltInSort() : new InsertionSort();
                Show(sorter.Sort(_manager.Devices, compare));
                break;
            case "8":
                var report = HealthReport.Build(_manager.Devices);
                File.WriteAllText("report.txt", report);
                Console.WriteLine(report + "Saved to report.txt");
                Logger.Instance.Log("Report exported");
                break;
            default:
                Console.WriteLine("Unknown choice.");
                break;
        }
    }
    private void Save() { _repo.Save(_manager.Devices); Console.WriteLine("Saved."); }

    private static void Show(IEnumerable<Device> devices)
    {
        if (!devices.Any()) Console.WriteLine("No devices.");
        foreach (var d in devices) Console.WriteLine(d);
    }
    private static string Ask(string label)
    {
        Console.Write($"{label}: ");
        // null means the input stream closed, so exit the menu.
        return Console.ReadLine()?.Trim() ?? "0";
    }
}
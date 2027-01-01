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
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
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
            Console.WriteLine("  9. Delete Record");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("  0. Exit");
            Console.WriteLine("========================================");
            var choice = Ask("Enter your choice");
            if (choice == "0") break;
            try
            {
                Handle(choice);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException
                or KeyNotFoundException or IOException or UnauthorizedAccessException)
            {
                ShowError(ex.Message);
            }
        }
        Logger.Instance.Log("Application closed");
    }

    private void Handle(string choice)
    {
        switch (choice)
        {
            case "1":
                var type = AskUntilValid("Type (router/switch/sensor)", value =>
                {
                    if (value.ToLower() is not ("router" or "switch" or "sensor"))
                        throw new ArgumentException("Type must be router, switch or sensor.");
                });
                if (type == null) break;
                var newId = AskUntilValid("Unique ID", value =>
                {
                    if (value == "") throw new ArgumentException("ID is required.");
                    _manager.CheckId(value);
                });
                if (newId == null) break;
                var name = AskUntilValid("Name", value => CheckNewName(value));
                if (name == null) break;
                var ip = AskUntilValid("IP address", value => CheckNewIp(value));
                if (ip == null) break;
                _manager.Add(DeviceFactory.Create(type, newId, name, ip));
                Save();
                break;
            case "2":
                // Find the device first, so we can keep the value not being edited.
                var device = AskForDevice();
                if (device == null) break;
                var field = AskOption("Edit what? (1 Name, 2 IP)", 2);
                if (field == null) break;
                var newValue = field == "1"
                    ? AskUntilValid("New name", value => CheckNewName(value, device.Id))
                    : AskUntilValid("New IP", value => CheckNewIp(value, device.Id));
                if (newValue == null) break;
                _manager.Update(device.Id,
                    field == "1" ? newValue : device.Name,
                    field == "2" ? newValue : device.IpAddress);
                Save();
                break;
            case "3":
                var target = AskForDevice();
                if (target == null) break;
                var status = AskOption("Status (1 Online, 2 Offline, 3 Maintenance)", 3);
                if (status == null) break;
                _manager.SetStatus(target.Id, (DeviceStatus)(int.Parse(status) - 1));
                Save();
                break;
            case "4":
                Show(_manager.Devices);
                break;
            case "5":
                var found = AskForDevice();
                if (found != null) Console.WriteLine(found);
                break;
            case "6":
                var text = AskUntilValid("Name or IP text", value =>
                {
                    if (value == "") throw new ArgumentException("Type something to search for.");
                });
                if (text != null) Show(Search.Linear(_manager.Devices, text));
                break;
            case "7":
                var by = AskOption("Sort by (1 ID, 2 Name, 3 Status)", 3);
                if (by == null) break;
                var method = AskOption("Method (1 Insertion, 2 Built-in)", 2);
                if (method == null) break;
                Comparison<Device> compare = by switch
                {
                    "1" => Search.CompareById,
                    "2" => (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
                    _ => (a, b) => a.Status.CompareTo(b.Status)
                };
                ISortStrategy sorter = method == "1" ? new InsertionSort() : new BuiltInSort();
                Show(sorter.Sort(_manager.Devices, compare));
                break;
            case "8":
                var report = HealthReport.Build(_manager.Devices);
                File.WriteAllText("report.txt", report);
                Console.WriteLine(report + "Saved to report.txt");
                Logger.Instance.Log("Report exported");
                break;
            case "9":
                
                    // Ask how to delete: repeat until 1, 2 or 3 (0 cancels).
                    var deleteBy = Ask("Delete by (1 ID, 2 Name, 3 IP)");
                    while (deleteBy != "0" && deleteBy != "1" && deleteBy != "2" && deleteBy != "3")
                    {
                        Console.WriteLine("Error: Enter 1, 2 or 3 (0 to cancel).");
                        deleteBy = Ask("Delete by (1 ID, 2 Name, 3 IP)");
                    }
                    if (deleteBy == "0") break;

                    // Ask for the value until a device is found.
                    Device? match = null;
                    while (match == null)
                    {
                    var label = deleteBy == "1" ? "ID" : deleteBy == "2" ? "name" : "IP address";
                    var value = Ask($"Enter the {label}");
                    if (value == "0") break;
                        match = _manager.Devices.FirstOrDefault(d =>
                            (deleteBy == "1" ? d.Id : deleteBy == "2" ? d.Name : d.IpAddress)
                                .Equals(value, StringComparison.OrdinalIgnoreCase));
                    if (match == null) Console.WriteLine($"Error: No device with that {label} (0 to cancel).");
                }
                    if (match == null) break;

                    // Show the device and confirm before deleting.
                    Console.WriteLine(match);
                    if (Ask("Are you sure? (y/n)").ToLower() == "y")
                    {
                        _manager.Remove(match.Id);
                        Save();
                    }
                    else Console.WriteLine("Delete cancelled.");
                    break;
                
            default:
                ShowError("Choose a number from 0 to 8.");
                break;
        }
    }

    // Asks for an ID until it exists, then finds it with binary search.
    private Device? AskForDevice()
    {
        if (_manager.Devices.Count == 0)
        {
            Console.WriteLine("No devices yet. Add one first.");
            return null;
        }
        var sorted = new BuiltInSort().Sort(_manager.Devices, Search.CompareById);
        var id = AskUntilValid("ID", value =>
        {
            if (Search.BinaryById(sorted, value) == null)
                throw new ArgumentException($"No device with ID {value}.");
        });
        return id == null ? null : Search.BinaryById(sorted, id);
    }

    private void CheckNewName(string value, string? ownId = null)
    {
        if (value == "") throw new ArgumentException("Name is required.");
        _manager.CheckName(value, ownId);
    }

    private void CheckNewIp(string value, string? ownId = null)
    {
        if (!System.Net.IPAddress.TryParse(value, out var address) || address.ToString() != value
            || value.Split('.').Length != 4)
            throw new ArgumentException("Enter a valid IPv4 address, e.g. 192.168.1.10");
        _manager.CheckIp(value, ownId);
    }

    // For numbered choices from 1 to max.
    private static string? AskOption(string label, int max) =>
        AskUntilValid(label, value =>
        {
            if (!int.TryParse(value, out int n) || n < 1 || n > max || value != n.ToString())
                throw new ArgumentException($"Enter a number from 1 to {max}.");
        });

    // Repeats the same question until the answer is valid. 0 cancels.
    private static string? AskUntilValid(string label, Action<string> check)
    {
        while (true)
        {
            var value = Ask(label);
            if (value == "0") return null;
            try
            {
                check(value);
                return value;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                ShowError($"{ex.Message} (type 0 to cancel)");
            }
        }
    }

    private static void ShowError(string message)
    {
        Console.WriteLine($"Error: {message}");
        Logger.Instance.Log($"Error: {message}");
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
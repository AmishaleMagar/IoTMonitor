namespace IoTMonitor;
// Binary and linear search.
public static class Search
{
    public static int CompareById(Device a, Device b) =>
        string.Compare(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);
    // Binary search, O(log n). The list MUST already be sorted by ID.
    public static Device? BinaryById(IReadOnlyList<Device> sorted, string id)
    {
        int low = 0, high = sorted.Count - 1;
        while (low <= high)
        {
            int mid = (low + high) / 2;
            int result = string.Compare(sorted[mid].Id, id, StringComparison.OrdinalIgnoreCase);
            if (result == 0) return sorted[mid];
            if (result < 0) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }
    // Linear search, O(n): matches part of a name or IP.
    public static List<Device> Linear(IEnumerable<Device> devices, string text)
    {
        var found = new List<Device>();
        foreach (var d in devices)
            if (d.Name.Contains(text, StringComparison.OrdinalIgnoreCase) || d.IpAddress.Contains(text))
                found.Add(d);
        return found;
    }
}
  
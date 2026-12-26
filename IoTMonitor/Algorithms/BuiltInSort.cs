namespace IoTMonitor;
// Built-in sort, O(n log n), used for comparison.
public class BuiltInSort : ISortStrategy
{
    public List<Device> Sort(IEnumerable<Device> devices, Comparison<Device> compare)
    {
        var list = devices.ToList();
        list.Sort(compare);
        return list;
    }
}
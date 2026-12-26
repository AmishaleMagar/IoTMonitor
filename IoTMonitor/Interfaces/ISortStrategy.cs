namespace IoTMonitor;
// Strategy pattern: sorting methods are interchangeable.
public interface ISortStrategy
{
    List<Device> Sort(IEnumerable<Device> devices, Comparison<Device> compare);
}
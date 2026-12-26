namespace IoTMonitor;
// Manual insertion sort, O(n^2).
public class InsertionSort : ISortStrategy
{
    public List<Device> Sort(IEnumerable<Device> devices, Comparison<Device> compare)
    {
        var list = devices.ToList(); // copy, so the original is untouched
        for (int i = 1; i < list.Count; i++)
        {
            var current = list[i];
            int j = i - 1;
            while (j >= 0 && compare(list[j], current) > 0)
            {
                list[j + 1] = list[j]; // shift bigger items right
                j--;
            }
            list[j + 1] = current;
        }
        return list;
    }
}
public class PriorityQueue
{
    private readonly List<PriorityItem> _queue = new List<PriorityItem>();

    public void Enqueue(string value, int priority)
    {
        _queue.Add(new PriorityItem { Value = value, Priority = priority });
    }

    public string Dequeue()
    {
        if (_queue.Count == 0)
            throw new InvalidOperationException("The queue is empty.");

        int highPriorityIndex = 0;
        for (int index = 1; index < _queue.Count; index++)
        {
            if (_queue[index].Priority > _queue[highPriorityIndex].Priority)
                highPriorityIndex = index;
        }

        string value = _queue[highPriorityIndex].Value;
        _queue.RemoveAt(highPriorityIndex);
        return value;
    }

    public bool IsEmpty()
    {
        return _queue.Count == 0;
    }
}

public class PriorityItem
{
    public string Value { get; set; }
    public int Priority { get; set; }
}

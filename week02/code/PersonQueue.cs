public class PersonQueue
{
    private readonly List<Person> _queue = new List<Person>();

    public void Enqueue(Person person)
    {
        // Ajouter à la fin (FIFO)
        _queue.Add(person);
    }

    public Person Dequeue()
    {
        if (_queue.Count == 0)
            throw new System.InvalidOperationException("The queue is empty.");

        var first = _queue[0];
        _queue.RemoveAt(0);
        return first;
    }

    public bool IsEmpty()
    {
        return _queue.Count == 0;
    }
}

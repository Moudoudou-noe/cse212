public class TakingTurnsQueue
{
    private readonly PersonQueue _people = new PersonQueue();

    public void AddPerson(Person person)
    {
        _people.Enqueue(person);
    }

    public Person GetNextPerson()
    {
        if (_people.IsEmpty())
            throw new InvalidOperationException("No one in the queue.");

        Person person = _people.Dequeue();

        if (person.Turns <= 0)
        {
            // Infini : on le remet tel quel
            _people.Enqueue(person);
        }
        else if (person.Turns > 1)
        {
            // Décrémente puis remet
            person.Turns -= 1;
            _people.Enqueue(person);
        }
        // Si Turns == 1, on ne le remet pas

        return person;
    }

    public bool IsEmpty()
    {
        return _people.IsEmpty();
    }
}

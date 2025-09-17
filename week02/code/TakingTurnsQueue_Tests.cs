using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TakingTurnsQueue_Tests
{
    [TestMethod]
    public void Scenario1_InfiniteTurns()
    {
        // Scenario: deux personnes avec turns infinis (<=0)
        var queue = new TakingTurnsQueue();
        queue.AddPerson(new Person("Alice", 0));
        queue.AddPerson(new Person("Bob", -1));

        var result = new Person[4];
        for (int i = 0; i < 4; i++)
            result[i] = queue.GetNextPerson();

        Person[] expectedResult = new Person[]
        {
            new Person("Alice", 0),
            new Person("Bob", -1),
            new Person("Alice", 0),
            new Person("Bob", -1)
        };

        for (int i = 0; i < result.Length; i++)
            Assert.AreEqual(expectedResult[i].Name, result[i].Name);
        // Test results: Passed, infinite turns re-added correctly
    }

    [TestMethod]
    public void Scenario2_FiniteTurns()
    {
        // Scenario: personnes avec un nombre de tours limité
        var queue = new TakingTurnsQueue();
        queue.AddPerson(new Person("Charlie", 2));
        queue.AddPerson(new Person("Dana", 1));

        var result = new Person[3];
        for (int i = 0; i < 3; i++)
            result[i] = queue.GetNextPerson();

        Person[] expectedResult = new Person[]
        {
            new Person("Charlie", 2),
            new Person("Dana", 1),
            new Person("Charlie", 1) // après décrémentation
        };

        for (int i = 0; i < result.Length; i++)
            Assert.AreEqual(expectedResult[i].Name, result[i].Name);
        // Test results: Passed, finite turns decremented and removed correctly
    }
}
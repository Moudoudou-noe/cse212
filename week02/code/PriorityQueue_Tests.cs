using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class PriorityQueue_Tests
{
    [TestMethod]
    public void Dequeue_returns_highest_priority_item()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("Low", 1);
        pq.Enqueue("High", 5);
        pq.Enqueue("Medium", 3);

        string result = pq.Dequeue();
        Assert.AreEqual("High", result);
    }

    [TestMethod]
    public void Tie_breaker_keeps_fifo_for_equal_priority()
    {
        var pq = new PriorityQueue();
        pq.Enqueue("First", 2);
        pq.Enqueue("Second", 2);

        string result = pq.Dequeue();
        Assert.AreEqual("First", result);
    }

    [TestMethod]
    public void Dequeue_on_empty_throws_exception()
    {
        var pq = new PriorityQueue();
        Assert.ThrowsException<InvalidOperationException>(() => pq.Dequeue());
    }
}
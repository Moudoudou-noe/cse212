public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    /// <summary>
    /// Insert a value into the subtree rooted at this node.
    /// Only unique values are inserted (duplicates ignored).
    /// </summary>
    public void Insert(int value)
    {
        if (value == Data)
        {
            // do not insert duplicates
            return;
        }
        else if (value < Data)
        {
            if (Left is null)
            {
                Left = new Node(value);
            }
            else
            {
                Left.Insert(value);
            }
        }
        else // value > Data
        {
            if (Right is null)
            {
                Right = new Node(value);
            }
            else
            {
                Right.Insert(value);
            }
        }
    }

    /// <summary>
    /// Check to see if the subtree contains a certain value
    /// </summary>
    /// <param name="value">The value to look for</param>
    /// <returns>true if found, otherwise false</returns>
    public bool Contains(int value)
    {
        if (value == Data) return true;
        if (value < Data)
        {
            return Left is not null && Left.Contains(value);
        }
        else
        {
            return Right is not null && Right.Contains(value);
        }
    }

    /// <summary>
    /// Get the height of this subtree. A leaf node has height 1.
    /// </summary>
    public int GetHeight()
    {
        int leftHeight = Left?.GetHeight() ?? 0;
        int rightHeight = Right?.GetHeight() ?? 0;
        return 1 + (leftHeight > rightHeight ? leftHeight : rightHeight);
    }
}

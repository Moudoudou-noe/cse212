public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.
    /// For example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.
    /// Assume that length is a positive integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // PLAN:
        // 1. Create an array of size 'length'
        // 2. Fill each cell of the array with the corresponding multiple:
        // → at index i, enter: number * (i + 1)
        // 3. Return the filled array

        double[] multiples = new double[length];
        for (int i = 0; i < length; i++)
        {
            multiples[i] = number * (i + 1);
        }

        return multiples;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'. For example,
    /// if the data is List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and amount is 3,
    /// then the list after the function runs should be List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // PLAN:
        // 1. Calculate how many elements will be moved: the last 'amount' elements
        // 2. Use GetRange to get:
        // - the end of the list (the elements to move to the beginning)
        // - the beginning of the list (the elements that follow)
        // 3. Empty the original list
        // 4. Add the end first, then the beginning (reverse order)

        int count = data.Count;
        List<int> end = data.GetRange(count - amount, amount);
        List<int> start = data.GetRange(0, count - amount);

        data.Clear();
        data.AddRange(end);
        data.AddRange(start);
    }
}
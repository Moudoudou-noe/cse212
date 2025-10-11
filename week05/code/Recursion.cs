// ...existing code...
using System.Collections.Generic;
using System;


public static class Recursion
{
    public static int SumSquaresRecursive(int n)
    {
        if (n <= 0) return 0;
        return n * n + SumSquaresRecursive(n - 1);
    }

    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }
        for (int i = 0; i < letters.Length; i++)
        {
            char c = letters[i];
            string remaining = letters.Substring(0, i) + letters.Substring(i + 1);
            PermutationsChoose(results, remaining, size, word + c);
        }
    }

    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        // initialiser le cache dès le départ pour que les appels récurrents partagent la même table
        if (remember == null) remember = new Dictionary<int, decimal>();

        if (remember.ContainsKey(s)) return remember[s];

        if (s < 0)
        {
            return 0m;
        }

        if (s == 0)
        {
            remember[s] = 1m; // une façon de "ne rien faire"
            return 1m;
        }

        // pour s >= 1, calcul récursif avec mémoïsation
        decimal ways = CountWaysToClimb(s - 1, remember) + CountWaysToClimb(s - 2, remember) + CountWaysToClimb(s - 3, remember);
        remember[s] = ways;
        return ways;
    }

    public static void WildcardBinary(string pattern, List<string> results)
    {
        int idx = pattern.IndexOf('*');
        if (idx == -1)
        {
            results.Add(pattern);
            return;
        }
        string with0 = pattern.Substring(0, idx) + '0' + pattern.Substring(idx + 1);
        string with1 = pattern.Substring(0, idx) + '1' + pattern.Substring(idx + 1);
        WildcardBinary(with0, results);
        WildcardBinary(with1, results);
    }

    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        if (currPath == null)
            currPath = new List<ValueTuple<int, int>>();

        currPath.Add((x, y));

        if (maze.IsEnd(x, y))
        {
            results.Add(currPath.AsString());
            currPath.RemoveAt(currPath.Count - 1);
            return;
        }

        int[,] directions = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

        for (int i = 0; i < 4; i++)
        {
            int newX = x + directions[i, 0];
            int newY = y + directions[i, 1];

            if (maze.IsValidMove(currPath, newX, newY))
            {
                SolveMaze(results, maze, newX, newY, currPath);
            }
        }

        currPath.RemoveAt(currPath.Count - 1);
    }
}
// ...existing code...
namespace ConsoleApp1.Classes.Items;

public class Mouse
{
    public int MinimumTotal(IList<IList<int>> triangle)
    {
        int n = triangle.Count;
        int?[][] memo = new int?[n][];
        for (int i = 0; i < n; i++)
        {
            memo[i] = new int?[i + 1];
        }

        return DFS(triangle, 0, 0, memo);
    }

    private int DFS(IList<IList<int>> triangle, int row, int col, int?[][] memo)
    {
        if (row == triangle.Count - 1)
        {
            return triangle[row][col];
        }

        if (memo[row][col].HasValue)
        {
            return memo[row][col].Value;
        }

        int left = DFS(triangle, row + 1, col, memo);
        int right = DFS(triangle, row + 1, col + 1, memo);

        memo[row][col] = triangle[row][col] + Math.Min(left, right);
        return memo[row][col].Value;
    }
}

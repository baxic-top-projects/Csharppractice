using System;
using System.Collections.Generic;

namespace Program;

public class Tv : Object
{
    public override int Stand()
    {
        return 0;
    }

    /// <summary>
    /// Counts the number of islands in a 2D grid.
    /// '1' represents land and '0' represents water.
    /// Uses BFS as in the provided Solution code.
    /// </summary>
    public int NumIslands(char[][] grid)
    {
        if (grid == null || grid.Length == 0)
        {
            return 0;
        }

        int rows = grid.Length;
        int cols = grid[0].Length;
        int islandCount = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (grid[i][j] == '1')
                {
                    islandCount++;
                    BFS(grid, i, j);
                }
            }
        }

        return islandCount;
    }

    private void BFS(char[][] grid, int row, int col)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        Queue<(int, int)> queue = new Queue<(int, int)>();
        queue.Enqueue((row, col));
        grid[row][col] = '0';

        int[][] directions = new int[][]
        {
            new[] {-1, 0}, // up
            new[] {1, 0},  // down
            new[] {0, -1}, // left
            new[] {0, 1}   // right
        };

        while (queue.Count > 0)
        {
            var (currRow, currCol) = queue.Dequeue();

            foreach (var dir in directions)
            {
                int newRow = currRow + dir[0];
                int newCol = currCol + dir[1];

                if (newRow >= 0 && newRow < rows &&
                    newCol >= 0 && newCol < cols &&
                    grid[newRow][newCol] == '1')
                {
                    grid[newRow][newCol] = '0';
                    queue.Enqueue((newRow, newCol));
                }
            }
        }
    }
}


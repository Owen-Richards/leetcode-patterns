// Number of Islands (LeetCode #200)
// Pattern: Graph Traversal (Grid DFS/BFS)
// Difficulty: Medium
// Link: https://leetcode.com/problems/number-of-islands/

// Problem Statement:
// Given an m x n 2D binary grid which represents a map of '1's (land) and '0's (water),
// return the number of islands.
// An island is surrounded by water and is formed by connecting adjacent lands
// horizontally or vertically.

// Example:
// Input: grid = [
//   ["1","1","0","0","0"],
//   ["1","1","0","0","0"],
//   ["0","0","1","0","0"],
//   ["0","0","0","1","1"]
// ]
// Output: 3

using System;
using System.Collections.Generic;

public class Solution
{
    private static readonly int[] DR = { -1, 1, 0, 0 };
    private static readonly int[] DC = { 0, 0, -1, 1 };

    /// <summary>
    /// DFS approach: For each unvisited land cell, perform DFS to mark entire island.
    ///
    /// Time Complexity: O(m * n)
    /// Space Complexity: O(m * n) for recursion stack in worst case
    /// </summary>
    public int NumIslands(char[][] grid)
    {
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;
        int islands = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r][c] == '1')
                {
                    islands++;
                    DFS(grid, r, c);
                }
            }
        }

        return islands;
    }

    private void DFS(char[][] grid, int row, int col)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        // Boundary and water check
        if (row < 0 || row >= rows || col < 0 || col >= cols || grid[row][col] != '1')
            return;

        // Mark as visited (sink the island)
        grid[row][col] = '0';

        // Explore all 4 directions
        for (int i = 0; i < 4; i++)
        {
            DFS(grid, row + DR[i], col + DC[i]);
        }
    }

    /// <summary>
    /// BFS approach: Use queue to explore island level by level.
    ///
    /// Time Complexity: O(m * n)
    /// Space Complexity: O(min(m, n)) - queue size in worst case
    /// </summary>
    public int NumIslandsBFS(char[][] grid)
    {
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;
        int islands = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r][c] == '1')
                {
                    islands++;
                    BFS(grid, r, c);
                }
            }
        }

        return islands;
    }

    private void BFS(char[][] grid, int startRow, int startCol)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        var queue = new Queue<(int row, int col)>();
        queue.Enqueue((startRow, startCol));
        grid[startRow][startCol] = '0';  // Mark as visited

        while (queue.Count > 0)
        {
            var (row, col) = queue.Dequeue();

            for (int i = 0; i < 4; i++)
            {
                int newRow = row + DR[i];
                int newCol = col + DC[i];

                if (newRow >= 0 && newRow < rows &&
                    newCol >= 0 && newCol < cols &&
                    grid[newRow][newCol] == '1')
                {
                    grid[newRow][newCol] = '0';  // Mark as visited
                    queue.Enqueue((newRow, newCol));
                }
            }
        }
    }

    /// <summary>
    /// Union-Find approach: Connect adjacent land cells.
    /// Count distinct sets at the end.
    /// </summary>
    public int NumIslandsUnionFind(char[][] grid)
    {
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;

        var uf = new UnionFind(rows * cols);
        int waterCount = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r][c] == '0')
                {
                    waterCount++;
                }
                else
                {
                    // Connect with right and down neighbors
                    if (r + 1 < rows && grid[r + 1][c] == '1')
                    {
                        uf.Union(r * cols + c, (r + 1) * cols + c);
                    }
                    if (c + 1 < cols && grid[r][c + 1] == '1')
                    {
                        uf.Union(r * cols + c, r * cols + c + 1);
                    }
                }
            }
        }

        return uf.Count - waterCount;
    }
}

public class UnionFind
{
    private int[] parent;
    private int[] rank;
    public int Count { get; private set; }

    public UnionFind(int n)
    {
        parent = new int[n];
        rank = new int[n];
        Count = n;

        for (int i = 0; i < n; i++)
        {
            parent[i] = i;
            rank[i] = 0;
        }
    }

    public int Find(int x)
    {
        if (parent[x] != x)
        {
            parent[x] = Find(parent[x]);  // Path compression
        }
        return parent[x];
    }

    public void Union(int x, int y)
    {
        int rootX = Find(x);
        int rootY = Find(y);

        if (rootX != rootY)
        {
            // Union by rank
            if (rank[rootX] < rank[rootY])
            {
                parent[rootX] = rootY;
            }
            else if (rank[rootX] > rank[rootY])
            {
                parent[rootY] = rootX;
            }
            else
            {
                parent[rootY] = rootX;
                rank[rootX]++;
            }
            Count--;
        }
    }
}

// Visual Walkthrough (DFS):
// Grid:
// 1 1 0 0 0
// 1 1 0 0 0
// 0 0 1 0 0
// 0 0 0 1 1
//
// Start at (0,0): Found '1', islands = 1
//   DFS sinks: (0,0) -> (0,1) -> (1,0) -> (1,1)
//
// Grid becomes:
// 0 0 0 0 0
// 0 0 0 0 0
// 0 0 1 0 0
// 0 0 0 1 1
//
// Continue scanning, find (2,2): islands = 2
//   DFS sinks: (2,2)
//
// Find (3,3): islands = 3
//   DFS sinks: (3,3) -> (3,4)
//
// Answer: 3 islands

// Test Cases:
// [["1","1","1","1","0"],["1","1","0","1","0"],["1","1","0","0","0"],["0","0","0","0","0"]] -> 1
// [["1","1","0","0","0"],["1","1","0","0","0"],["0","0","1","0","0"],["0","0","0","1","1"]] -> 3

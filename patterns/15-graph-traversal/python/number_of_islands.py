# Number of Islands (LeetCode #200)
# Pattern: Graph Traversal (Grid DFS/BFS)
# Difficulty: Medium
# Link: https://leetcode.com/problems/number-of-islands/

# Problem Statement:
# Given an m x n 2D binary grid which represents a map of '1's (land) and '0's (water),
# return the number of islands.

from typing import List
from collections import deque


def num_islands_dfs(grid: List[List[str]]) -> int:
    """
    DFS approach: For each unvisited land cell, perform DFS to mark entire island.

    Time Complexity: O(m * n)
    Space Complexity: O(m * n) for recursion stack in worst case

    Args:
        grid: 2D grid of '1's and '0's

    Returns:
        Number of islands
    """
    if not grid:
        return 0

    rows, cols = len(grid), len(grid[0])
    islands = 0

    def dfs(r: int, c: int) -> None:
        # Boundary and water check
        if r < 0 or r >= rows or c < 0 or c >= cols or grid[r][c] != "1":
            return

        # Mark as visited (sink the island)
        grid[r][c] = "0"

        # Explore all 4 directions
        dfs(r - 1, c)
        dfs(r + 1, c)
        dfs(r, c - 1)
        dfs(r, c + 1)

    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "1":
                islands += 1
                dfs(r, c)

    return islands


def num_islands_bfs(grid: List[List[str]]) -> int:
    """
    BFS approach: Use queue to explore island level by level.

    Time Complexity: O(m * n)
    Space Complexity: O(min(m, n)) - queue size in worst case

    Args:
        grid: 2D grid of '1's and '0's

    Returns:
        Number of islands
    """
    if not grid:
        return 0

    rows, cols = len(grid), len(grid[0])
    islands = 0
    directions = [(-1, 0), (1, 0), (0, -1), (0, 1)]

    def bfs(start_r: int, start_c: int) -> None:
        queue = deque([(start_r, start_c)])
        grid[start_r][start_c] = "0"  # Mark as visited

        while queue:
            r, c = queue.popleft()

            for dr, dc in directions:
                new_r, new_c = r + dr, c + dc

                if (
                    0 <= new_r < rows
                    and 0 <= new_c < cols
                    and grid[new_r][new_c] == "1"
                ):
                    grid[new_r][new_c] = "0"  # Mark as visited
                    queue.append((new_r, new_c))

    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "1":
                islands += 1
                bfs(r, c)

    return islands


class UnionFind:
    """Union-Find data structure with path compression and union by rank."""

    def __init__(self, n: int):
        self.parent = list(range(n))
        self.rank = [0] * n
        self.count = n

    def find(self, x: int) -> int:
        if self.parent[x] != x:
            self.parent[x] = self.find(self.parent[x])  # Path compression
        return self.parent[x]

    def union(self, x: int, y: int) -> None:
        root_x, root_y = self.find(x), self.find(y)

        if root_x != root_y:
            # Union by rank
            if self.rank[root_x] < self.rank[root_y]:
                self.parent[root_x] = root_y
            elif self.rank[root_x] > self.rank[root_y]:
                self.parent[root_y] = root_x
            else:
                self.parent[root_y] = root_x
                self.rank[root_x] += 1
            self.count -= 1


def num_islands_union_find(grid: List[List[str]]) -> int:
    """
    Union-Find approach: Connect adjacent land cells. Count distinct sets.

    Time Complexity: O(m * n * alpha(m * n)), nearly O(m * n)
    Space Complexity: O(m * n)

    Args:
        grid: 2D grid of '1's and '0's

    Returns:
        Number of islands
    """
    if not grid:
        return 0

    rows, cols = len(grid), len(grid[0])
    uf = UnionFind(rows * cols)
    water_count = 0

    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "0":
                water_count += 1
            else:
                # Connect with right and down neighbors
                if r + 1 < rows and grid[r + 1][c] == "1":
                    uf.union(r * cols + c, (r + 1) * cols + c)
                if c + 1 < cols and grid[r][c + 1] == "1":
                    uf.union(r * cols + c, r * cols + c + 1)

    return uf.count - water_count


# Visual Walkthrough:
# Grid:
# 1 1 0 0 0
# 1 1 0 0 0
# 0 0 1 0 0
# 0 0 0 1 1
#
# DFS from (0,0) sinks the first island
# DFS from (2,2) sinks the second island
# DFS from (3,3) sinks the third island
# Answer: 3


# Test Cases
if __name__ == "__main__":
    # Test case 1
    grid1 = [
        ["1", "1", "1", "1", "0"],
        ["1", "1", "0", "1", "0"],
        ["1", "1", "0", "0", "0"],
        ["0", "0", "0", "0", "0"],
    ]
    # Make a copy since DFS modifies the grid
    assert num_islands_dfs([row[:] for row in grid1]) == 1

    # Test case 2
    grid2 = [
        ["1", "1", "0", "0", "0"],
        ["1", "1", "0", "0", "0"],
        ["0", "0", "1", "0", "0"],
        ["0", "0", "0", "1", "1"],
    ]
    assert num_islands_dfs([row[:] for row in grid2]) == 3

    # Test BFS version
    assert num_islands_bfs([row[:] for row in grid2]) == 3

    # Test Union-Find version
    assert num_islands_union_find([row[:] for row in grid2]) == 3

    # Test case 3: Empty grid
    assert num_islands_dfs([]) == 0

    # Test case 4: Single cell
    assert num_islands_dfs([["1"]]) == 1
    assert num_islands_dfs([["0"]]) == 0

    print("All test cases passed!")

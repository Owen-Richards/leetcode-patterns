// Number of Islands (LeetCode #200)
// Pattern: Graph Traversal (Grid DFS/BFS)
// Difficulty: Medium
// Link: https://leetcode.com/problems/number-of-islands/

// Problem Statement:
// Given an m x n 2D binary grid which represents a map of '1's (land) and '0's (water),
// return the number of islands.

const DIRECTIONS = [
  [-1, 0],
  [1, 0],
  [0, -1],
  [0, 1],
];

/**
 * DFS approach: For each unvisited land cell, perform DFS to mark entire island.
 *
 * Time Complexity: O(m * n)
 * Space Complexity: O(m * n) for recursion stack in worst case
 *
 * @param grid - 2D grid of '1's and '0's
 * @returns Number of islands
 */
function numIslandsDFS(grid: string[][]): number {
  if (!grid || grid.length === 0) {
    return 0;
  }

  const rows = grid.length;
  const cols = grid[0].length;
  let islands = 0;

  function dfs(r: number, c: number): void {
    // Boundary and water check
    if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] !== "1") {
      return;
    }

    // Mark as visited (sink the island)
    grid[r][c] = "0";

    // Explore all 4 directions
    for (const [dr, dc] of DIRECTIONS) {
      dfs(r + dr, c + dc);
    }
  }

  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === "1") {
        islands++;
        dfs(r, c);
      }
    }
  }

  return islands;
}

/**
 * BFS approach: Use queue to explore island level by level.
 *
 * Time Complexity: O(m * n)
 * Space Complexity: O(min(m, n)) - queue size in worst case
 *
 * @param grid - 2D grid of '1's and '0's
 * @returns Number of islands
 */
function numIslandsBFS(grid: string[][]): number {
  if (!grid || grid.length === 0) {
    return 0;
  }

  const rows = grid.length;
  const cols = grid[0].length;
  let islands = 0;

  function bfs(startR: number, startC: number): void {
    const queue: [number, number][] = [[startR, startC]];
    grid[startR][startC] = "0"; // Mark as visited

    while (queue.length > 0) {
      const [r, c] = queue.shift()!;

      for (const [dr, dc] of DIRECTIONS) {
        const newR = r + dr;
        const newC = c + dc;

        if (
          newR >= 0 &&
          newR < rows &&
          newC >= 0 &&
          newC < cols &&
          grid[newR][newC] === "1"
        ) {
          grid[newR][newC] = "0"; // Mark as visited
          queue.push([newR, newC]);
        }
      }
    }
  }

  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === "1") {
        islands++;
        bfs(r, c);
      }
    }
  }

  return islands;
}

/**
 * Union-Find data structure with path compression and union by rank.
 */
class UnionFind {
  private parent: number[];
  private rank: number[];
  public count: number;

  constructor(n: number) {
    this.parent = Array.from({ length: n }, (_, i) => i);
    this.rank = new Array(n).fill(0);
    this.count = n;
  }

  find(x: number): number {
    if (this.parent[x] !== x) {
      this.parent[x] = this.find(this.parent[x]); // Path compression
    }
    return this.parent[x];
  }

  union(x: number, y: number): void {
    const rootX = this.find(x);
    const rootY = this.find(y);

    if (rootX !== rootY) {
      // Union by rank
      if (this.rank[rootX] < this.rank[rootY]) {
        this.parent[rootX] = rootY;
      } else if (this.rank[rootX] > this.rank[rootY]) {
        this.parent[rootY] = rootX;
      } else {
        this.parent[rootY] = rootX;
        this.rank[rootX]++;
      }
      this.count--;
    }
  }
}

/**
 * Union-Find approach: Connect adjacent land cells. Count distinct sets.
 *
 * Time Complexity: O(m * n * alpha(m * n)), nearly O(m * n)
 * Space Complexity: O(m * n)
 *
 * @param grid - 2D grid of '1's and '0's
 * @returns Number of islands
 */
function numIslandsUnionFind(grid: string[][]): number {
  if (!grid || grid.length === 0) {
    return 0;
  }

  const rows = grid.length;
  const cols = grid[0].length;
  const uf = new UnionFind(rows * cols);
  let waterCount = 0;

  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === "0") {
        waterCount++;
      } else {
        // Connect with right and down neighbors
        if (r + 1 < rows && grid[r + 1][c] === "1") {
          uf.union(r * cols + c, (r + 1) * cols + c);
        }
        if (c + 1 < cols && grid[r][c + 1] === "1") {
          uf.union(r * cols + c, r * cols + c + 1);
        }
      }
    }
  }

  return uf.count - waterCount;
}

// Helper to clone grid for testing
function cloneGrid(grid: string[][]): string[][] {
  return grid.map((row) => [...row]);
}

// Test Cases
function runTests(): void {
  // Test case 1
  const grid1 = [
    ["1", "1", "1", "1", "0"],
    ["1", "1", "0", "1", "0"],
    ["1", "1", "0", "0", "0"],
    ["0", "0", "0", "0", "0"],
  ];
  console.assert(numIslandsDFS(cloneGrid(grid1)) === 1, "Test 1 failed");

  // Test case 2
  const grid2 = [
    ["1", "1", "0", "0", "0"],
    ["1", "1", "0", "0", "0"],
    ["0", "0", "1", "0", "0"],
    ["0", "0", "0", "1", "1"],
  ];
  console.assert(numIslandsDFS(cloneGrid(grid2)) === 3, "Test 2 failed");

  // Test BFS version
  console.assert(numIslandsBFS(cloneGrid(grid2)) === 3, "BFS test failed");

  // Test Union-Find version
  console.assert(
    numIslandsUnionFind(cloneGrid(grid2)) === 3,
    "Union-Find test failed"
  );

  // Test case 3: Empty grid
  console.assert(numIslandsDFS([]) === 0, "Empty grid test failed");

  // Test case 4: Single cell
  console.assert(numIslandsDFS([["1"]]) === 1, "Single land test failed");
  console.assert(numIslandsDFS([["0"]]) === 0, "Single water test failed");

  console.log("All test cases passed!");
}

runTests();

export { numIslandsDFS, numIslandsBFS, numIslandsUnionFind };

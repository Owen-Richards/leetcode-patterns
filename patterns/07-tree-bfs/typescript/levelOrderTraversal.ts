// Binary Tree Level Order Traversal (LeetCode #102)
// Pattern: Tree BFS
// Difficulty: Medium
// Link: https://leetcode.com/problems/binary-tree-level-order-traversal/

// Problem Statement:
// Given the root of a binary tree, return the level order traversal of its nodes' values.

class TreeNode {
  val: number;
  left: TreeNode | null;
  right: TreeNode | null;

  constructor(
    val = 0,
    left: TreeNode | null = null,
    right: TreeNode | null = null
  ) {
    this.val = val;
    this.left = left;
    this.right = right;
  }
}

/**
 * BFS level order traversal using a queue.
 * Process nodes level by level.
 *
 * Time Complexity: O(n) - visit each node once
 * Space Complexity: O(w) - max width of tree
 *
 * @param root - Root of binary tree
 * @returns Array of arrays containing values at each level
 */
function levelOrder(root: TreeNode | null): number[][] {
  const result: number[][] = [];

  if (!root) {
    return result;
  }

  const queue: TreeNode[] = [root];

  while (queue.length > 0) {
    const levelSize = queue.length;
    const currentLevel: number[] = [];

    for (let i = 0; i < levelSize; i++) {
      const node = queue.shift()!;
      currentLevel.push(node.val);

      if (node.left) {
        queue.push(node.left);
      }
      if (node.right) {
        queue.push(node.right);
      }
    }

    result.push(currentLevel);
  }

  return result;
}

/**
 * DFS approach using recursion with level tracking.
 * Alternative to BFS.
 *
 * @param root - Root of binary tree
 * @returns Array of arrays containing values at each level
 */
function levelOrderDFS(root: TreeNode | null): number[][] {
  const result: number[][] = [];

  function dfs(node: TreeNode | null, level: number): void {
    if (!node) {
      return;
    }

    // Add new array for new level
    if (level >= result.length) {
      result.push([]);
    }

    result[level].push(node.val);

    dfs(node.left, level + 1);
    dfs(node.right, level + 1);
  }

  dfs(root, 0);
  return result;
}

/**
 * Level Order Traversal II (LeetCode #107) - Bottom-up level order.
 *
 * @param root - Root of binary tree
 * @returns Array of arrays containing values at each level (bottom-up)
 */
function levelOrderBottom(root: TreeNode | null): number[][] {
  const result: number[][] = [];

  if (!root) {
    return result;
  }

  const queue: TreeNode[] = [root];

  while (queue.length > 0) {
    const levelSize = queue.length;
    const currentLevel: number[] = [];

    for (let i = 0; i < levelSize; i++) {
      const node = queue.shift()!;
      currentLevel.push(node.val);

      if (node.left) {
        queue.push(node.left);
      }
      if (node.right) {
        queue.push(node.right);
      }
    }

    // Insert at beginning instead of end
    result.unshift(currentLevel);
  }

  return result;
}

// Helper to compare arrays
function arraysEqual(a: number[][], b: number[][]): boolean {
  if (a.length !== b.length) return false;
  for (let i = 0; i < a.length; i++) {
    if (a[i].length !== b[i].length) return false;
    for (let j = 0; j < a[i].length; j++) {
      if (a[i][j] !== b[i][j]) return false;
    }
  }
  return true;
}

// Test Cases
function runTests(): void {
  // Build test tree
  //     3
  //    / \
  //   9  20
  //     /  \
  //    15   7
  const root = new TreeNode(3);
  root.left = new TreeNode(9);
  root.right = new TreeNode(20);
  root.right.left = new TreeNode(15);
  root.right.right = new TreeNode(7);

  // Test level order
  const result = levelOrder(root);
  console.assert(
    arraysEqual(result, [[3], [9, 20], [15, 7]]),
    "Level order test failed"
  );

  // Test DFS version
  const resultDFS = levelOrderDFS(root);
  console.assert(
    arraysEqual(resultDFS, [[3], [9, 20], [15, 7]]),
    "DFS test failed"
  );

  // Test bottom-up
  const resultBottom = levelOrderBottom(root);
  console.assert(
    arraysEqual(resultBottom, [[15, 7], [9, 20], [3]]),
    "Bottom-up test failed"
  );

  // Test empty tree
  console.assert(arraysEqual(levelOrder(null), []), "Empty tree test failed");

  // Test single node
  const single = new TreeNode(1);
  console.assert(
    arraysEqual(levelOrder(single), [[1]]),
    "Single node test failed"
  );

  console.log("All test cases passed!");
}

runTests();

export { TreeNode, levelOrder, levelOrderDFS, levelOrderBottom };

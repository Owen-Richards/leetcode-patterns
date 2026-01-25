// Path Sum (LeetCode #112)
// Pattern: Tree DFS
// Difficulty: Easy
// Link: https://leetcode.com/problems/path-sum/

// Problem Statement:
// Given the root of a binary tree and an integer targetSum, return true if the tree
// has a root-to-leaf path such that adding up all the values along the path equals targetSum.

class TreeNode {
  val: number;
  left: TreeNode | null;
  right: TreeNode | null;

  constructor(val = 0, left: TreeNode | null = null, right: TreeNode | null = null) {
    this.val = val;
    this.left = left;
    this.right = right;
  }
}

/**
 * Checks if there exists a root-to-leaf path with the given sum.
 * Recursive DFS approach - subtracts current value and checks leaves.
 *
 * Time Complexity: O(n) - visit each node once
 * Space Complexity: O(h) - recursion stack, h is height
 *
 * @param root - Root of binary tree
 * @param targetSum - Target sum to find
 * @returns True if path exists with target sum
 */
function hasPathSum(root: TreeNode | null, targetSum: number): boolean {
  if (!root) {
    return false;
  }

  // Check if this is a leaf node with matching remaining sum
  if (!root.left && !root.right) {
    return root.val === targetSum;
  }

  // Recursively check left and right subtrees with reduced target
  const remainingSum = targetSum - root.val;
  return (
    hasPathSum(root.left, remainingSum) || hasPathSum(root.right, remainingSum)
  );
}

/**
 * Iterative DFS using a stack.
 * Stores [node, remaining sum] pairs.
 *
 * @param root - Root of binary tree
 * @param targetSum - Target sum to find
 * @returns True if path exists with target sum
 */
function hasPathSumIterative(root: TreeNode | null, targetSum: number): boolean {
  if (!root) {
    return false;
  }

  const stack: [TreeNode, number][] = [[root, targetSum - root.val]];

  while (stack.length > 0) {
    const [node, remainingSum] = stack.pop()!;

    // Check if leaf with zero remaining sum
    if (!node.left && !node.right && remainingSum === 0) {
      return true;
    }

    // Add children to stack
    if (node.right) {
      stack.push([node.right, remainingSum - node.right.val]);
    }

    if (node.left) {
      stack.push([node.left, remainingSum - node.left.val]);
    }
  }

  return false;
}

/**
 * Returns all paths that sum to targetSum (Path Sum II - LeetCode #113).
 *
 * @param root - Root of binary tree
 * @param targetSum - Target sum to find
 * @returns Array of all paths that sum to target
 */
function pathSum(root: TreeNode | null, targetSum: number): number[][] {
  const result: number[][] = [];
  const currentPath: number[] = [];

  function findPaths(node: TreeNode | null, remainingSum: number): void {
    if (!node) {
      return;
    }

    // Add current node to path
    currentPath.push(node.val);

    // Check if leaf with matching sum
    if (!node.left && !node.right && node.val === remainingSum) {
      result.push([...currentPath]);
    } else {
      // Continue DFS
      findPaths(node.left, remainingSum - node.val);
      findPaths(node.right, remainingSum - node.val);
    }

    // Backtrack - remove current node from path
    currentPath.pop();
  }

  findPaths(root, targetSum);
  return result;
}

// Test Cases
function runTests(): void {
  // Build test tree
  //        5
  //       / \
  //      4   8
  //     /   / \
  //    11  13  4
  //   /  \      \
  //  7    2      1

  const root = new TreeNode(5);
  root.left = new TreeNode(4);
  root.right = new TreeNode(8);
  root.left.left = new TreeNode(11);
  root.right.left = new TreeNode(13);
  root.right.right = new TreeNode(4);
  root.left.left.left = new TreeNode(7);
  root.left.left.right = new TreeNode(2);
  root.right.right.right = new TreeNode(1);

  // Test case 1: Path exists
  console.assert(hasPathSum(root, 22) === true, "Test 1 failed");

  // Test case 2: Path doesn't exist
  console.assert(hasPathSum(root, 5) === false, "Test 2 failed");

  // Test case 3: Single node, match
  const single = new TreeNode(1);
  console.assert(hasPathSum(single, 1) === true, "Test 3 failed");

  // Test case 4: Single node, no match
  console.assert(hasPathSum(single, 2) === false, "Test 4 failed");

  // Test case 5: Empty tree
  console.assert(hasPathSum(null, 0) === false, "Test 5 failed");

  // Test iterative version
  console.assert(hasPathSumIterative(root, 22) === true, "Iterative test failed");

  // Test path sum II
  const paths = pathSum(root, 22);
  const hasExpectedPath = paths.some(
    (path) =>
      path.length === 4 &&
      path[0] === 5 &&
      path[1] === 4 &&
      path[2] === 11 &&
      path[3] === 2
  );
  console.assert(hasExpectedPath, "Path Sum II test failed");

  console.log("All test cases passed!");
}

runTests();

export { TreeNode, hasPathSum, hasPathSumIterative, pathSum };

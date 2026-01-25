// Validate Binary Search Tree (LeetCode #98)
// Pattern: Tree DFS
// Difficulty: Medium
// Link: https://leetcode.com/problems/validate-binary-search-tree/

// Problem Statement:
// Determine if a binary tree is a valid BST.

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
 * Validates BST using range-based DFS.
 * Each node must be within a valid range (min, max).
 *
 * Time Complexity: O(n) - visit each node once
 * Space Complexity: O(h) - recursion stack
 *
 * @param root - Root of binary tree
 * @returns True if tree is valid BST
 */
function isValidBST(root: TreeNode | null): boolean {
  function validate(
    node: TreeNode | null,
    minVal: number,
    maxVal: number
  ): boolean {
    if (!node) {
      return true;
    }

    // Check if current node violates the range
    if (node.val <= minVal || node.val >= maxVal) {
      return false;
    }

    // Left subtree: all values must be < node.val (update max)
    // Right subtree: all values must be > node.val (update min)
    return (
      validate(node.left, minVal, node.val) &&
      validate(node.right, node.val, maxVal)
    );
  }

  return validate(root, -Infinity, Infinity);
}

/**
 * Alternative: Inorder traversal should produce sorted sequence.
 *
 * @param root - Root of binary tree
 * @returns True if tree is valid BST
 */
function isValidBSTInorder(root: TreeNode | null): boolean {
  const stack: TreeNode[] = [];
  let current = root;
  let prev = -Infinity;

  while (current || stack.length > 0) {
    // Go to leftmost node
    while (current) {
      stack.push(current);
      current = current.left;
    }

    current = stack.pop()!;

    // Check if inorder sequence is increasing
    if (current.val <= prev) {
      return false;
    }
    prev = current.val;

    current = current.right;
  }

  return true;
}

/**
 * Recursive inorder approach with previous value tracking.
 *
 * @param root - Root of binary tree
 * @returns True if tree is valid BST
 */
function isValidBSTInorderRecursive(root: TreeNode | null): boolean {
  let prev = -Infinity;

  function inorderCheck(node: TreeNode | null): boolean {
    if (!node) {
      return true;
    }

    // Check left subtree
    if (!inorderCheck(node.left)) {
      return false;
    }

    // Check current node against previous
    if (node.val <= prev) {
      return false;
    }

    prev = node.val;

    // Check right subtree
    return inorderCheck(node.right);
  }

  return inorderCheck(root);
}

// Test Cases
function runTests(): void {
  // Test case 1: Valid BST
  //     2
  //    / \
  //   1   3
  const validRoot = new TreeNode(2);
  validRoot.left = new TreeNode(1);
  validRoot.right = new TreeNode(3);
  console.assert(isValidBST(validRoot) === true, "Test 1 failed");

  // Test case 2: Invalid BST
  //     5
  //    / \
  //   1   4
  //      / \
  //     3   6
  const invalidRoot = new TreeNode(5);
  invalidRoot.left = new TreeNode(1);
  invalidRoot.right = new TreeNode(4);
  invalidRoot.right.left = new TreeNode(3);
  invalidRoot.right.right = new TreeNode(6);
  console.assert(isValidBST(invalidRoot) === false, "Test 2 failed");

  // Test case 3: Single node
  const single = new TreeNode(1);
  console.assert(isValidBST(single) === true, "Test 3 failed");

  // Test case 4: Empty tree
  console.assert(isValidBST(null) === true, "Test 4 failed");

  // Test case 5: Same values (invalid)
  const sameVal = new TreeNode(1);
  sameVal.left = new TreeNode(1);
  console.assert(isValidBST(sameVal) === false, "Test 5 failed");

  // Test inorder approaches
  console.assert(
    isValidBSTInorder(validRoot) === true,
    "Inorder iterative test failed"
  );
  console.assert(
    isValidBSTInorder(invalidRoot) === false,
    "Inorder iterative invalid test failed"
  );
  console.assert(
    isValidBSTInorderRecursive(validRoot) === true,
    "Inorder recursive test failed"
  );

  console.log("All test cases passed!");
}

runTests();

export { TreeNode, isValidBST, isValidBSTInorder, isValidBSTInorderRecursive };

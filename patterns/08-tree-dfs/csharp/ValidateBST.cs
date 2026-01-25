// Validate Binary Search Tree (LeetCode #98)
// Pattern: Tree DFS
// Difficulty: Medium
// Link: https://leetcode.com/problems/validate-binary-search-tree/

// Problem Statement:
// Given the root of a binary tree, determine if it is a valid binary search tree (BST).
// A valid BST is defined as:
// - The left subtree of a node contains only nodes with keys less than the node's key.
// - The right subtree of a node contains only nodes with keys greater than the node's key.
// - Both the left and right subtrees must also be binary search trees.

// Example 1:
//     2
//    / \
//   1   3
// Output: true

// Example 2:
//     5
//    / \
//   1   4
//      / \
//     3   6
// Output: false (4's left child 3 is less than root 5, but should be > 5)

using System;
using System.Collections.Generic;

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

public class Solution
{
    /// <summary>
    /// Validates BST using range-based DFS.
    /// Each node must be within a valid range (min, max).
    ///
    /// Time Complexity: O(n) - visit each node once
    /// Space Complexity: O(h) - recursion stack
    /// </summary>
    public bool IsValidBST(TreeNode root)
    {
        return Validate(root, null, null);
    }

    private bool Validate(TreeNode node, long? min, long? max)
    {
        if (node == null)
            return true;

        // Check if current node violates the range
        if ((min.HasValue && node.val <= min.Value) ||
            (max.HasValue && node.val >= max.Value))
        {
            return false;
        }

        // Left subtree: all values must be < node.val (update max)
        // Right subtree: all values must be > node.val (update min)
        return Validate(node.left, min, node.val) &&
               Validate(node.right, node.val, max);
    }

    /// <summary>
    /// Alternative: Inorder traversal should produce sorted sequence.
    /// </summary>
    public bool IsValidBSTInorder(TreeNode root)
    {
        var stack = new Stack<TreeNode>();
        TreeNode current = root;
        long? prev = null;

        while (current != null || stack.Count > 0)
        {
            // Go to leftmost node
            while (current != null)
            {
                stack.Push(current);
                current = current.left;
            }

            current = stack.Pop();

            // Check if inorder sequence is increasing
            if (prev.HasValue && current.val <= prev.Value)
            {
                return false;
            }
            prev = current.val;

            current = current.right;
        }

        return true;
    }

    /// <summary>
    /// Recursive inorder approach with previous value tracking.
    /// </summary>
    private long? previousValue = null;

    public bool IsValidBSTInorderRecursive(TreeNode root)
    {
        previousValue = null;
        return InorderCheck(root);
    }

    private bool InorderCheck(TreeNode node)
    {
        if (node == null)
            return true;

        // Check left subtree
        if (!InorderCheck(node.left))
            return false;

        // Check current node against previous
        if (previousValue.HasValue && node.val <= previousValue.Value)
            return false;

        previousValue = node.val;

        // Check right subtree
        return InorderCheck(node.right);
    }
}

// Visual Walkthrough for Range Approach:
// Tree:
//     5
//    / \
//   1   4
//      / \
//     3   6
//
// Validate(5, null, null)
//   -> Validate(1, null, 5)  // left subtree must be < 5
//      -> Validate(null, null, 1) = true
//      -> Validate(null, 1, 5) = true
//      -> returns true
//   -> Validate(4, 5, null)  // right subtree must be > 5
//      -> 4 <= 5 VIOLATION! returns false
// Result: false

// Why Range Approach Works:
// - A BST property must hold for ALL ancestors, not just parent
// - By passing min/max ranges, we ensure:
//   - Left subtree values are less than current AND all ancestors above
//   - Right subtree values are greater than current AND all ancestors above

// Test Cases:
// [2,1,3] -> true
// [5,1,4,null,null,3,6] -> false
// [1] -> true
// [] -> true
// [2147483647] -> true (handle int overflow)

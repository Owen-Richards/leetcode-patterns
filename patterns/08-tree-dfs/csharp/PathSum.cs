// Path Sum (LeetCode #112)
// Pattern: Tree DFS
// Difficulty: Easy
// Link: https://leetcode.com/problems/path-sum/

// Problem Statement:
// Given the root of a binary tree and an integer targetSum, return true if the tree
// has a root-to-leaf path such that adding up all the values along the path equals targetSum.
// A leaf is a node with no children.

// Example:
//        5
//       / \
//      4   8
//     /   / \
//    11  13  4
//   /  \      \
//  7    2      1
// Input: root = [5,4,8,11,null,13,4,7,2,null,null,null,1], targetSum = 22
// Output: true (path: 5 -> 4 -> 11 -> 2)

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
    /// Checks if there exists a root-to-leaf path with the given sum.
    /// Recursive DFS approach - subtracts current value and checks leaves.
    ///
    /// Time Complexity: O(n) - visit each node once
    /// Space Complexity: O(h) - recursion stack, h is height
    /// </summary>
    public bool HasPathSum(TreeNode root, int targetSum)
    {
        if (root == null)
            return false;

        // Check if this is a leaf node with matching remaining sum
        if (root.left == null && root.right == null)
            return root.val == targetSum;

        // Recursively check left and right subtrees with reduced target
        int remainingSum = targetSum - root.val;
        return HasPathSum(root.left, remainingSum) || HasPathSum(root.right, remainingSum);
    }

    /// <summary>
    /// Iterative DFS using a stack.
    /// Stores (node, remaining sum) pairs.
    /// </summary>
    public bool HasPathSumIterative(TreeNode root, int targetSum)
    {
        if (root == null)
            return false;

        var stack = new Stack<(TreeNode node, int sum)>();
        stack.Push((root, targetSum - root.val));

        while (stack.Count > 0)
        {
            var (node, remainingSum) = stack.Pop();

            // Check if leaf with zero remaining sum
            if (node.left == null && node.right == null && remainingSum == 0)
                return true;

            // Add children to stack
            if (node.right != null)
                stack.Push((node.right, remainingSum - node.right.val));

            if (node.left != null)
                stack.Push((node.left, remainingSum - node.left.val));
        }

        return false;
    }

    /// <summary>
    /// Returns all paths that sum to targetSum (Path Sum II - LeetCode #113).
    /// </summary>
    public IList<IList<int>> PathSum(TreeNode root, int targetSum)
    {
        var result = new List<IList<int>>();
        var currentPath = new List<int>();
        FindPaths(root, targetSum, currentPath, result);
        return result;
    }

    private void FindPaths(TreeNode node, int remainingSum, List<int> currentPath, List<IList<int>> result)
    {
        if (node == null)
            return;

        // Add current node to path
        currentPath.Add(node.val);

        // Check if leaf with matching sum
        if (node.left == null && node.right == null && node.val == remainingSum)
        {
            result.Add(new List<int>(currentPath));
        }
        else
        {
            // Continue DFS
            FindPaths(node.left, remainingSum - node.val, currentPath, result);
            FindPaths(node.right, remainingSum - node.val, currentPath, result);
        }

        // Backtrack - remove current node from path
        currentPath.RemoveAt(currentPath.Count - 1);
    }
}

// Visual Walkthrough for HasPathSum:
// Tree:
//        5
//       / \
//      4   8
//     /   / \
//    11  13  4
//   /  \      \
//  7    2      1
// targetSum = 22
//
// DFS calls:
// HasPathSum(5, 22) -> HasPathSum(4, 17) or HasPathSum(8, 14)
// HasPathSum(4, 17) -> HasPathSum(11, 13)
// HasPathSum(11, 13) -> HasPathSum(7, 2) or HasPathSum(2, 2)
// HasPathSum(7, 2) -> leaf, 7 != 2, return false
// HasPathSum(2, 2) -> leaf, 2 == 2, return true!
//
// Path found: 5 -> 4 -> 11 -> 2 = 22

// Test Cases:
// Example tree with targetSum=22 -> true
// Single node [1], targetSum=1 -> true
// Single node [1], targetSum=2 -> false
// Empty tree, any sum -> false
// [1,2], targetSum=1 -> false (1 is not a leaf)

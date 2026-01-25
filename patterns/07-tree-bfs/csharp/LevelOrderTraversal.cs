// Binary Tree Level Order Traversal (LeetCode #102)
// Pattern: Tree BFS
// Difficulty: Medium
// Link: https://leetcode.com/problems/binary-tree-level-order-traversal/

// Problem Statement:
// Given the root of a binary tree, return the level order traversal of its nodes' values.
// (i.e., from left to right, level by level).

// Example:
//     3
//    / \
//   9  20
//     /  \
//    15   7
// Output: [[3],[9,20],[15,7]]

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
    /// BFS level order traversal using a queue.
    /// Process nodes level by level.
    ///
    /// Time Complexity: O(n) - visit each node once
    /// Space Complexity: O(w) - max width of tree
    /// </summary>
    public IList<IList<int>> LevelOrder(TreeNode root)
    {
        var result = new List<IList<int>>();

        if (root == null)
            return result;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            var currentLevel = new List<int>();

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();
                currentLevel.Add(node.val);

                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            result.Add(currentLevel);
        }

        return result;
    }

    /// <summary>
    /// DFS approach using recursion with level tracking.
    /// Alternative to BFS.
    /// </summary>
    public IList<IList<int>> LevelOrderDFS(TreeNode root)
    {
        var result = new List<IList<int>>();
        DFS(root, 0, result);
        return result;
    }

    private void DFS(TreeNode node, int level, List<IList<int>> result)
    {
        if (node == null)
            return;

        // Add new list for new level
        if (level >= result.Count)
        {
            result.Add(new List<int>());
        }

        result[level].Add(node.val);

        DFS(node.left, level + 1, result);
        DFS(node.right, level + 1, result);
    }

    /// <summary>
    /// Level Order Traversal II (LeetCode #107) - Bottom-up level order.
    /// </summary>
    public IList<IList<int>> LevelOrderBottom(TreeNode root)
    {
        var result = new List<IList<int>>();

        if (root == null)
            return result;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            var currentLevel = new List<int>();

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();
                currentLevel.Add(node.val);

                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            // Insert at beginning instead of end
            result.Insert(0, currentLevel);
        }

        return result;
    }
}

// Visual Walkthrough:
// Tree:
//     3
//    / \
//   9  20
//     /  \
//    15   7
//
// Step 1: queue = [3]
//         levelSize = 1
//         Process 3, add 9 and 20 to queue
//         currentLevel = [3]
//         result = [[3]]
//
// Step 2: queue = [9, 20]
//         levelSize = 2
//         Process 9, no children
//         Process 20, add 15 and 7 to queue
//         currentLevel = [9, 20]
//         result = [[3], [9, 20]]
//
// Step 3: queue = [15, 7]
//         levelSize = 2
//         Process 15, no children
//         Process 7, no children
//         currentLevel = [15, 7]
//         result = [[3], [9, 20], [15, 7]]
//
// Queue empty, return result

// Test Cases:
// [3,9,20,null,null,15,7] -> [[3],[9,20],[15,7]]
// [1] -> [[1]]
// [] -> []

# Binary Tree Level Order Traversal (LeetCode #102)
# Pattern: Tree BFS
# Difficulty: Medium
# Link: https://leetcode.com/problems/binary-tree-level-order-traversal/

# Problem Statement:
# Given the root of a binary tree, return the level order traversal of its nodes' values.

from typing import List, Optional
from collections import deque


class TreeNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


def level_order(root: Optional[TreeNode]) -> List[List[int]]:
    """
    BFS level order traversal using a queue.
    Process nodes level by level.

    Time Complexity: O(n) - visit each node once
    Space Complexity: O(w) - max width of tree

    Args:
        root: Root of binary tree

    Returns:
        List of lists containing values at each level
    """
    result = []

    if not root:
        return result

    queue = deque([root])

    while queue:
        level_size = len(queue)
        current_level = []

        for _ in range(level_size):
            node = queue.popleft()
            current_level.append(node.val)

            if node.left:
                queue.append(node.left)
            if node.right:
                queue.append(node.right)

        result.append(current_level)

    return result


def level_order_dfs(root: Optional[TreeNode]) -> List[List[int]]:
    """
    DFS approach using recursion with level tracking.
    Alternative to BFS.

    Args:
        root: Root of binary tree

    Returns:
        List of lists containing values at each level
    """
    result = []

    def dfs(node: Optional[TreeNode], level: int) -> None:
        if not node:
            return

        # Add new list for new level
        if level >= len(result):
            result.append([])

        result[level].append(node.val)

        dfs(node.left, level + 1)
        dfs(node.right, level + 1)

    dfs(root, 0)
    return result


def level_order_bottom(root: Optional[TreeNode]) -> List[List[int]]:
    """
    Level Order Traversal II (LeetCode #107) - Bottom-up level order.

    Args:
        root: Root of binary tree

    Returns:
        List of lists containing values at each level (bottom-up)
    """
    result = []

    if not root:
        return result

    queue = deque([root])

    while queue:
        level_size = len(queue)
        current_level = []

        for _ in range(level_size):
            node = queue.popleft()
            current_level.append(node.val)

            if node.left:
                queue.append(node.left)
            if node.right:
                queue.append(node.right)

        # Insert at beginning instead of end
        result.insert(0, current_level)

    return result


# Visual Walkthrough:
# Tree:
#     3
#    / \
#   9  20
#     /  \
#    15   7
#
# Level 0: [3]
# Level 1: [9, 20]
# Level 2: [15, 7]
# Result: [[3], [9, 20], [15, 7]]


# Test Cases
if __name__ == "__main__":
    # Build test tree
    #     3
    #    / \
    #   9  20
    #     /  \
    #    15   7
    root = TreeNode(3)
    root.left = TreeNode(9)
    root.right = TreeNode(20)
    root.right.left = TreeNode(15)
    root.right.right = TreeNode(7)

    # Test level order
    result = level_order(root)
    assert result == [[3], [9, 20], [15, 7]]

    # Test DFS version
    result_dfs = level_order_dfs(root)
    assert result_dfs == [[3], [9, 20], [15, 7]]

    # Test bottom-up
    result_bottom = level_order_bottom(root)
    assert result_bottom == [[15, 7], [9, 20], [3]]

    # Test empty tree
    assert level_order(None) == []

    # Test single node
    single = TreeNode(1)
    assert level_order(single) == [[1]]

    print("All test cases passed!")

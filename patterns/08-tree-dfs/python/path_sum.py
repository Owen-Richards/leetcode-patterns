# Path Sum (LeetCode #112)
# Pattern: Tree DFS
# Difficulty: Easy
# Link: https://leetcode.com/problems/path-sum/

# Problem Statement:
# Given the root of a binary tree and an integer targetSum, return true if the tree
# has a root-to-leaf path such that adding up all the values along the path equals targetSum.

from typing import List, Optional


class TreeNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


def has_path_sum(root: Optional[TreeNode], target_sum: int) -> bool:
    """
    Checks if there exists a root-to-leaf path with the given sum.
    Recursive DFS approach - subtracts current value and checks leaves.

    Time Complexity: O(n) - visit each node once
    Space Complexity: O(h) - recursion stack, h is height

    Args:
        root: Root of binary tree
        target_sum: Target sum to find

    Returns:
        True if path exists with target sum
    """
    if not root:
        return False

    # Check if this is a leaf node with matching remaining sum
    if not root.left and not root.right:
        return root.val == target_sum

    # Recursively check left and right subtrees with reduced target
    remaining_sum = target_sum - root.val
    return has_path_sum(root.left, remaining_sum) or has_path_sum(
        root.right, remaining_sum
    )


def has_path_sum_iterative(root: Optional[TreeNode], target_sum: int) -> bool:
    """
    Iterative DFS using a stack.
    Stores (node, remaining sum) pairs.

    Args:
        root: Root of binary tree
        target_sum: Target sum to find

    Returns:
        True if path exists with target sum
    """
    if not root:
        return False

    stack = [(root, target_sum - root.val)]

    while stack:
        node, remaining_sum = stack.pop()

        # Check if leaf with zero remaining sum
        if not node.left and not node.right and remaining_sum == 0:
            return True

        # Add children to stack
        if node.right:
            stack.append((node.right, remaining_sum - node.right.val))

        if node.left:
            stack.append((node.left, remaining_sum - node.left.val))

    return False


def path_sum(root: Optional[TreeNode], target_sum: int) -> List[List[int]]:
    """
    Returns all paths that sum to targetSum (Path Sum II - LeetCode #113).

    Args:
        root: Root of binary tree
        target_sum: Target sum to find

    Returns:
        List of all paths that sum to target
    """
    result = []
    current_path = []

    def find_paths(node: Optional[TreeNode], remaining_sum: int):
        if not node:
            return

        # Add current node to path
        current_path.append(node.val)

        # Check if leaf with matching sum
        if not node.left and not node.right and node.val == remaining_sum:
            result.append(current_path.copy())
        else:
            # Continue DFS
            find_paths(node.left, remaining_sum - node.val)
            find_paths(node.right, remaining_sum - node.val)

        # Backtrack - remove current node from path
        current_path.pop()

    find_paths(root, target_sum)
    return result


# Visual Walkthrough:
# Tree:
#        5
#       / \
#      4   8
#     /   / \
#    11  13  4
#   /  \      \
#  7    2      1
# target_sum = 22
#
# Path found: 5 -> 4 -> 11 -> 2 = 22


# Test Cases
if __name__ == "__main__":
    # Build test tree
    #        5
    #       / \
    #      4   8
    #     /   / \
    #    11  13  4
    #   /  \      \
    #  7    2      1

    root = TreeNode(5)
    root.left = TreeNode(4)
    root.right = TreeNode(8)
    root.left.left = TreeNode(11)
    root.right.left = TreeNode(13)
    root.right.right = TreeNode(4)
    root.left.left.left = TreeNode(7)
    root.left.left.right = TreeNode(2)
    root.right.right.right = TreeNode(1)

    # Test case 1: Path exists
    assert has_path_sum(root, 22) == True

    # Test case 2: Path doesn't exist
    assert has_path_sum(root, 5) == False

    # Test case 3: Single node, match
    single = TreeNode(1)
    assert has_path_sum(single, 1) == True

    # Test case 4: Single node, no match
    assert has_path_sum(single, 2) == False

    # Test case 5: Empty tree
    assert has_path_sum(None, 0) == False

    # Test iterative version
    assert has_path_sum_iterative(root, 22) == True

    # Test path sum II
    paths = path_sum(root, 22)
    assert [5, 4, 11, 2] in paths

    print("All test cases passed!")

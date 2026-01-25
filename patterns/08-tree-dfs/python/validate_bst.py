# Validate Binary Search Tree (LeetCode #98)
# Pattern: Tree DFS
# Difficulty: Medium
# Link: https://leetcode.com/problems/validate-binary-search-tree/

# Problem Statement:
# Determine if a binary tree is a valid BST.

from typing import Optional
import math


class TreeNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


def is_valid_bst(root: Optional[TreeNode]) -> bool:
    """
    Validates BST using range-based DFS.
    Each node must be within a valid range (min, max).

    Time Complexity: O(n) - visit each node once
    Space Complexity: O(h) - recursion stack

    Args:
        root: Root of binary tree

    Returns:
        True if tree is valid BST
    """

    def validate(node: Optional[TreeNode], min_val: float, max_val: float) -> bool:
        if not node:
            return True

        # Check if current node violates the range
        if node.val <= min_val or node.val >= max_val:
            return False

        # Left subtree: all values must be < node.val (update max)
        # Right subtree: all values must be > node.val (update min)
        return validate(node.left, min_val, node.val) and validate(
            node.right, node.val, max_val
        )

    return validate(root, float("-inf"), float("inf"))


def is_valid_bst_inorder(root: Optional[TreeNode]) -> bool:
    """
    Alternative: Inorder traversal should produce sorted sequence.

    Args:
        root: Root of binary tree

    Returns:
        True if tree is valid BST
    """
    stack = []
    current = root
    prev = float("-inf")

    while current or stack:
        # Go to leftmost node
        while current:
            stack.append(current)
            current = current.left

        current = stack.pop()

        # Check if inorder sequence is increasing
        if current.val <= prev:
            return False
        prev = current.val

        current = current.right

    return True


def is_valid_bst_inorder_recursive(root: Optional[TreeNode]) -> bool:
    """
    Recursive inorder approach with previous value tracking.

    Args:
        root: Root of binary tree

    Returns:
        True if tree is valid BST
    """
    prev = [float("-inf")]  # Use list to allow modification in nested function

    def inorder_check(node: Optional[TreeNode]) -> bool:
        if not node:
            return True

        # Check left subtree
        if not inorder_check(node.left):
            return False

        # Check current node against previous
        if node.val <= prev[0]:
            return False

        prev[0] = node.val

        # Check right subtree
        return inorder_check(node.right)

    return inorder_check(root)


# Visual Walkthrough:
# Invalid BST:
#     5
#    / \
#   1   4
#      / \
#     3   6
#
# validate(5, -inf, inf) -> OK
#   validate(1, -inf, 5) -> OK
#   validate(4, 5, inf) -> FAIL! 4 <= 5


# Test Cases
if __name__ == "__main__":
    # Test case 1: Valid BST
    #     2
    #    / \
    #   1   3
    valid_root = TreeNode(2)
    valid_root.left = TreeNode(1)
    valid_root.right = TreeNode(3)
    assert is_valid_bst(valid_root) == True

    # Test case 2: Invalid BST
    #     5
    #    / \
    #   1   4
    #      / \
    #     3   6
    invalid_root = TreeNode(5)
    invalid_root.left = TreeNode(1)
    invalid_root.right = TreeNode(4)
    invalid_root.right.left = TreeNode(3)
    invalid_root.right.right = TreeNode(6)
    assert is_valid_bst(invalid_root) == False

    # Test case 3: Single node
    single = TreeNode(1)
    assert is_valid_bst(single) == True

    # Test case 4: Empty tree
    assert is_valid_bst(None) == True

    # Test case 5: Same values (invalid)
    #     1
    #    /
    #   1
    same_val = TreeNode(1)
    same_val.left = TreeNode(1)
    assert is_valid_bst(same_val) == False

    # Test inorder approaches
    assert is_valid_bst_inorder(valid_root) == True
    assert is_valid_bst_inorder(invalid_root) == False
    assert is_valid_bst_inorder_recursive(valid_root) == True

    print("All test cases passed!")

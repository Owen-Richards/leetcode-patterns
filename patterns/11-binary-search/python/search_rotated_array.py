# Search in Rotated Sorted Array (LeetCode #33)
# Pattern: Binary Search
# Difficulty: Medium
# Link: https://leetcode.com/problems/search-in-rotated-sorted-array/

# Problem Statement:
# Given a rotated sorted array nums and a target, return the index of target or -1.

from typing import List


def search(nums: List[int], target: int) -> int:
    """
    Searches for target in a rotated sorted array using modified binary search.
    Key insight: At least one half is always sorted.

    Time Complexity: O(log n)
    Space Complexity: O(1)

    Args:
        nums: Rotated sorted array
        target: Value to find

    Returns:
        Index of target or -1 if not found
    """
    if not nums:
        return -1

    left, right = 0, len(nums) - 1

    while left <= right:
        mid = left + (right - left) // 2

        if nums[mid] == target:
            return mid

        # Determine which half is sorted
        if nums[left] <= nums[mid]:
            # Left half is sorted
            if nums[left] <= target < nums[mid]:
                # Target is in left sorted half
                right = mid - 1
            else:
                # Target is in right half
                left = mid + 1
        else:
            # Right half is sorted
            if nums[mid] < target <= nums[right]:
                # Target is in right sorted half
                left = mid + 1
            else:
                # Target is in left half
                right = mid - 1

    return -1


def search_with_pivot(nums: List[int], target: int) -> int:
    """
    Alternative approach: First find pivot, then binary search.

    Args:
        nums: Rotated sorted array
        target: Value to find

    Returns:
        Index of target or -1 if not found
    """
    if not nums:
        return -1

    n = len(nums)

    # Find the pivot (smallest element)
    pivot = find_pivot(nums)

    # Determine which half to search
    if pivot == 0 or target < nums[0]:
        # Search in right portion
        return binary_search(nums, pivot, n - 1, target)
    else:
        # Search in left portion
        return binary_search(nums, 0, pivot - 1, target)


def find_pivot(nums: List[int]) -> int:
    """Finds the index of the smallest element (rotation point)."""
    left, right = 0, len(nums) - 1

    while left < right:
        mid = left + (right - left) // 2

        if nums[mid] > nums[right]:
            left = mid + 1
        else:
            right = mid

    return left


def binary_search(nums: List[int], left: int, right: int, target: int) -> int:
    """Standard binary search within a range."""
    while left <= right:
        mid = left + (right - left) // 2

        if nums[mid] == target:
            return mid
        elif nums[mid] < target:
            left = mid + 1
        else:
            right = mid - 1

    return -1


# Visual Walkthrough:
# nums = [4, 5, 6, 7, 0, 1, 2], target = 0
#         0  1  2  3  4  5  6
#
# Step 1: left=0, right=6, mid=3
#         nums[mid]=7, nums[left]=4
#         4 <= 7, so left half [4,5,6,7] is sorted
#         Is 0 in [4,7)? No (0 < 4)
#         Move to right half: left=4
#
# Step 2: left=4, right=6, mid=5
#         nums[mid]=1, nums[left]=0
#         0 <= 1, so left half [0,1] is sorted
#         Is 0 in [0,1)? Yes!
#         Move right: right=4
#
# Step 3: left=4, right=4, mid=4
#         nums[mid]=0 == target
#         Return 4


# Test Cases
if __name__ == "__main__":
    # Test case 1: Normal case
    assert search([4, 5, 6, 7, 0, 1, 2], 0) == 4

    # Test case 2: Target not found
    assert search([4, 5, 6, 7, 0, 1, 2], 3) == -1

    # Test case 3: Single element, not found
    assert search([1], 0) == -1

    # Test case 4: Single element, found
    assert search([1], 1) == 0

    # Test case 5: Two elements
    assert search([3, 1], 1) == 1

    # Test case 6: No rotation
    assert search([1, 2, 3, 4, 5], 3) == 2

    # Test with pivot approach
    assert search_with_pivot([4, 5, 6, 7, 0, 1, 2], 0) == 4

    print("All test cases passed!")

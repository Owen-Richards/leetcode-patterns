# Find Peak Element (LeetCode #162)
# Pattern: Binary Search
# Difficulty: Medium
# Link: https://leetcode.com/problems/find-peak-element/

# Problem Statement:
# A peak element is strictly greater than its neighbors.
# Find a peak and return its index. O(log n) required.

from typing import List


def find_peak_element(nums: List[int]) -> int:
    """
    Finds a peak element using binary search.
    Key insight: If mid is on an increasing slope, peak is to the right.
                 If mid is on a decreasing slope, peak is to the left.

    Time Complexity: O(log n)
    Space Complexity: O(1)

    Args:
        nums: Array of integers

    Returns:
        Index of a peak element
    """
    if not nums:
        return -1

    left, right = 0, len(nums) - 1

    while left < right:
        mid = left + (right - left) // 2

        if nums[mid] > nums[mid + 1]:
            # We're on descending slope, peak is at mid or to the left
            right = mid
        else:
            # We're on ascending slope, peak is to the right
            left = mid + 1

    # left == right, pointing to a peak
    return left


def find_all_peaks(nums: List[int]) -> List[int]:
    """
    Alternative: Finds ALL peak elements (O(n), useful for understanding).

    Args:
        nums: Array of integers

    Returns:
        List of indices of all peak elements
    """
    if not nums:
        return []

    peaks = []
    n = len(nums)

    for i in range(n):
        left_ok = i == 0 or nums[i] > nums[i - 1]
        right_ok = i == n - 1 or nums[i] > nums[i + 1]

        if left_ok and right_ok:
            peaks.append(i)

    return peaks


# Visual Walkthrough:
# nums = [1, 2, 1, 3, 5, 6, 4]
#         0  1  2  3  4  5  6
#
# Step 1: left=0, right=6, mid=3
#         nums[3]=3, nums[4]=5
#         3 < 5, ascending slope -> peak to the right
#         left = 4
#
# Step 2: left=4, right=6, mid=5
#         nums[5]=6, nums[6]=4
#         6 > 4, descending slope -> peak at mid or left
#         right = 5
#
# Step 3: left=4, right=5, mid=4
#         nums[4]=5, nums[5]=6
#         5 < 6, ascending slope -> peak to the right
#         left = 5
#
# Step 4: left=5, right=5
#         Return 5 (nums[5]=6 is a peak)


# Test Cases
if __name__ == "__main__":
    # Test case 1: Normal case
    assert find_peak_element([1, 2, 3, 1]) == 2

    # Test case 2: Multiple peaks
    result = find_peak_element([1, 2, 1, 3, 5, 6, 4])
    assert result in [1, 5]  # Either peak is valid

    # Test case 3: Single element
    assert find_peak_element([1]) == 0

    # Test case 4: Two elements, ascending
    assert find_peak_element([1, 2]) == 1

    # Test case 5: Two elements, descending
    assert find_peak_element([2, 1]) == 0

    # Test case 6: Ascending array
    assert find_peak_element([1, 2, 3]) == 2

    # Test find all peaks
    assert find_all_peaks([1, 2, 1, 3, 5, 6, 4]) == [1, 5]

    print("All test cases passed!")

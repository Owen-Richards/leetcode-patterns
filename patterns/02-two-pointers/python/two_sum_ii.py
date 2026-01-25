# Two Sum II - Input Array Is Sorted (LeetCode #167)
# Pattern: Two Pointers (Converging)
# Difficulty: Medium
# Link: https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/

# Problem Statement:
# Given a 1-indexed array of integers numbers that is already sorted in non-decreasing order,
# find two numbers such that they add up to a specific target number.

from typing import List


def two_sum(numbers: List[int], target: int) -> List[int]:
    """
    Finds two numbers that add up to target using two pointers.
    Since array is sorted, we can use converging pointers.

    Time Complexity: O(n) - single pass through the array
    Space Complexity: O(1) - only using pointers

    Args:
        numbers: Sorted array of integers (1-indexed in problem)
        target: Target sum to find

    Returns:
        1-indexed positions of two numbers that sum to target
    """
    left = 0
    right = len(numbers) - 1

    while left < right:
        current_sum = numbers[left] + numbers[right]

        if current_sum == target:
            # Return 1-indexed result
            return [left + 1, right + 1]
        elif current_sum < target:
            # Need larger sum, move left pointer right
            left += 1
        else:
            # Need smaller sum, move right pointer left
            right -= 1

    # No solution found (shouldn't happen per problem constraints)
    return [-1, -1]


def two_sum_zero_indexed(numbers: List[int], target: int) -> List[int]:
    """
    Alternative: Returns 0-indexed result (for use with other problems)

    Args:
        numbers: Sorted array of integers
        target: Target sum to find

    Returns:
        0-indexed positions of two numbers that sum to target
    """
    left, right = 0, len(numbers) - 1

    while left < right:
        current_sum = numbers[left] + numbers[right]

        if current_sum == target:
            return [left, right]
        elif current_sum < target:
            left += 1
        else:
            right -= 1

    return [-1, -1]


# Visual Walkthrough:
# numbers = [2, 7, 11, 15], target = 9
#
# Step 1: left=0, right=3
#         sum = 2 + 15 = 17 > 9
#         Move right pointer left
#
# Step 2: left=0, right=2
#         sum = 2 + 11 = 13 > 9
#         Move right pointer left
#
# Step 3: left=0, right=1
#         sum = 2 + 7 = 9 == target
#         Return [1, 2] (1-indexed)


# Test Cases
if __name__ == "__main__":
    # Test case 1: Normal case
    assert two_sum([2, 7, 11, 15], 9) == [1, 2]

    # Test case 2: Three elements
    assert two_sum([2, 3, 4], 6) == [1, 3]

    # Test case 3: Negative numbers
    assert two_sum([-1, 0], -1) == [1, 2]

    # Test case 4: Duplicates
    assert two_sum([1, 2, 3, 4, 4, 9, 56, 90], 8) == [4, 5]

    # Test case 5: Two elements
    assert two_sum([5, 25], 30) == [1, 2]

    print("All test cases passed!")

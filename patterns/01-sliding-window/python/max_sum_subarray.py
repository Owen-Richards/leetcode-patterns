# Maximum Sum Subarray of Size K
# Pattern: Sliding Window (Fixed Size)
# Difficulty: Easy

# Problem Statement:
# Given an array of positive integers and a positive number k,
# find the maximum sum of any contiguous subarray of size k.

# Example:
# Input: [2, 1, 5, 1, 3, 2], k = 3
# Output: 9
# Explanation: Subarray [5, 1, 3] has the maximum sum of 9.

from typing import List, Tuple


def max_sum_subarray(nums: List[int], k: int) -> int:
    """
    Finds the maximum sum of any contiguous subarray of size k.

    Time Complexity: O(n) - single pass through the array
    Space Complexity: O(1) - only using variables

    Args:
        nums: List of positive integers
        k: Size of the subarray

    Returns:
        Maximum sum of any contiguous subarray of size k
    """
    if not nums or len(nums) < k or k <= 0:
        return 0

    # Calculate sum of first window
    window_sum = sum(nums[:k])
    max_sum = window_sum

    # Slide the window: add new element, remove old element
    for i in range(k, len(nums)):
        window_sum += nums[i] - nums[i - k]  # Slide the window
        max_sum = max(max_sum, window_sum)

    return max_sum


def max_sum_subarray_with_index(nums: List[int], k: int) -> Tuple[int, int]:
    """
    Alternative: Returns both the max sum and starting index of the subarray.

    Args:
        nums: List of positive integers
        k: Size of the subarray

    Returns:
        Tuple of (max_sum, start_index)
    """
    if not nums or len(nums) < k or k <= 0:
        return (0, -1)

    window_sum = sum(nums[:k])
    max_sum = window_sum
    start_index = 0

    for i in range(k, len(nums)):
        window_sum += nums[i] - nums[i - k]
        if window_sum > max_sum:
            max_sum = window_sum
            start_index = i - k + 1

    return (max_sum, start_index)


# Test Cases
if __name__ == "__main__":
    # Test case 1: Normal case
    assert max_sum_subarray([2, 1, 5, 1, 3, 2], 3) == 9  # [5, 1, 3]

    # Test case 2: Different k
    assert max_sum_subarray([2, 3, 4, 1, 5], 2) == 7  # [3, 4]

    # Test case 3: All same elements
    assert max_sum_subarray([1, 1, 1, 1, 1], 3) == 3

    # Test case 4: Single element
    assert max_sum_subarray([5], 1) == 5

    # Test case 5: k equals array length
    assert max_sum_subarray([1, 2, 3], 3) == 6

    # Test with index
    result = max_sum_subarray_with_index([2, 1, 5, 1, 3, 2], 3)
    assert result == (9, 2)  # Sum 9, starting at index 2

    print("All test cases passed!")

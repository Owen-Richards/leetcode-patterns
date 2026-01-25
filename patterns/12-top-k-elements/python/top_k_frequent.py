# Top K Frequent Elements (LeetCode #347)
# Pattern: Top K Elements
# Difficulty: Medium
# Link: https://leetcode.com/problems/top-k-frequent-elements/

# Problem Statement:
# Given an integer array nums and an integer k, return the k most frequent elements.

from typing import List
from collections import Counter
import heapq


def top_k_frequent_heap(nums: List[int], k: int) -> List[int]:
    """
    Heap approach: Use min-heap of size K to track most frequent.

    Time Complexity: O(n log k)
    Space Complexity: O(n) for frequency map + O(k) for heap

    Args:
        nums: Array of integers
        k: Number of top frequent elements to return

    Returns:
        K most frequent elements
    """
    # Count frequencies
    frequency = Counter(nums)

    # Use min-heap to keep K most frequent
    # Python's heapq is a min-heap, store (freq, num)
    min_heap = []

    for num, freq in frequency.items():
        heapq.heappush(min_heap, (freq, num))

        if len(min_heap) > k:
            heapq.heappop(min_heap)  # Remove least frequent

    # Extract K elements from heap
    return [num for freq, num in min_heap]


def top_k_frequent_bucket(nums: List[int], k: int) -> List[int]:
    """
    Bucket Sort approach: O(n) time but O(n) space.
    Frequencies are bounded by array length, so we can use bucket sort.

    Time Complexity: O(n)
    Space Complexity: O(n)

    Args:
        nums: Array of integers
        k: Number of top frequent elements to return

    Returns:
        K most frequent elements
    """
    # Count frequencies
    frequency = Counter(nums)

    # Create buckets where index = frequency
    buckets = [[] for _ in range(len(nums) + 1)]

    for num, freq in frequency.items():
        buckets[freq].append(num)

    # Collect top K from highest frequency buckets
    result = []
    for freq in range(len(buckets) - 1, -1, -1):
        for num in buckets[freq]:
            result.append(num)
            if len(result) == k:
                return result

    return result


def top_k_frequent_counter(nums: List[int], k: int) -> List[int]:
    """
    Using Python's Counter.most_common() - simplest approach.

    Time Complexity: O(n log n) in worst case
    Space Complexity: O(n)

    Args:
        nums: Array of integers
        k: Number of top frequent elements to return

    Returns:
        K most frequent elements
    """
    return [num for num, _ in Counter(nums).most_common(k)]


def top_k_frequent_quickselect(nums: List[int], k: int) -> List[int]:
    """
    QuickSelect approach: Partition around frequencies.
    Average O(n), worst case O(n^2).

    Args:
        nums: Array of integers
        k: Number of top frequent elements to return

    Returns:
        K most frequent elements
    """
    frequency = Counter(nums)
    unique = list(frequency.keys())
    n = len(unique)

    def partition(left: int, right: int) -> int:
        pivot_freq = frequency[unique[right]]
        i = left

        for j in range(left, right):
            if frequency[unique[j]] < pivot_freq:
                unique[i], unique[j] = unique[j], unique[i]
                i += 1

        unique[i], unique[right] = unique[right], unique[i]
        return i

    def quickselect(left: int, right: int, target: int) -> None:
        if left >= right:
            return

        pivot_index = partition(left, right)

        if pivot_index == target:
            return
        elif pivot_index < target:
            quickselect(pivot_index + 1, right, target)
        else:
            quickselect(left, pivot_index - 1, target)

    # Find the (n-k)th element, everything after is top k
    quickselect(0, n - 1, n - k)

    return unique[n - k :]


# Visual Walkthrough (Bucket Sort):
# nums = [1,1,1,2,2,3], k = 2
#
# Step 1: Count frequencies
# frequency = {1: 3, 2: 2, 3: 1}
#
# Step 2: Create buckets
# buckets[0] = []
# buckets[1] = [3]
# buckets[2] = [2]
# buckets[3] = [1]
# buckets[4] = []
# ...
#
# Step 3: Collect from highest frequency
# freq=3: add 1 -> result = [1]
# freq=2: add 2 -> result = [1, 2]
# len(result) == k, return [1, 2]


# Test Cases
if __name__ == "__main__":
    # Test case 1
    result = top_k_frequent_heap([1, 1, 1, 2, 2, 3], 2)
    assert set(result) == {1, 2}

    # Test case 2
    result = top_k_frequent_heap([1], 1)
    assert result == [1]

    # Test bucket sort
    result = top_k_frequent_bucket([1, 1, 1, 2, 2, 3], 2)
    assert set(result) == {1, 2}

    # Test Counter approach
    result = top_k_frequent_counter([1, 1, 1, 2, 2, 3], 2)
    assert set(result) == {1, 2}

    # Test quickselect
    result = top_k_frequent_quickselect([1, 1, 1, 2, 2, 3], 2)
    assert set(result) == {1, 2}

    print("All test cases passed!")

// Top K Frequent Elements (LeetCode #347)
// Pattern: Top K Elements
// Difficulty: Medium
// Link: https://leetcode.com/problems/top-k-frequent-elements/

// Problem Statement:
// Given an integer array nums and an integer k, return the k most frequent elements.
// You may return the answer in any order.

// Example:
// Input: nums = [1,1,1,2,2,3], k = 2
// Output: [1,2]

using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    /// <summary>
    /// Heap approach: Use min-heap of size K to track most frequent.
    ///
    /// Time Complexity: O(n log k)
    /// Space Complexity: O(n) for frequency map + O(k) for heap
    /// </summary>
    public int[] TopKFrequent(int[] nums, int k)
    {
        // Count frequencies
        var frequency = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            frequency[num] = frequency.GetValueOrDefault(num, 0) + 1;
        }

        // Use min-heap (PriorityQueue) to keep K most frequent
        // .NET 6+ has PriorityQueue
        var minHeap = new PriorityQueue<int, int>();

        foreach (var kvp in frequency)
        {
            minHeap.Enqueue(kvp.Key, kvp.Value);

            if (minHeap.Count > k)
            {
                minHeap.Dequeue();  // Remove least frequent
            }
        }

        // Extract K elements from heap
        var result = new int[k];
        for (int i = 0; i < k; i++)
        {
            result[i] = minHeap.Dequeue();
        }

        return result;
    }

    /// <summary>
    /// Bucket Sort approach: O(n) time but O(n) space.
    /// Frequencies are bounded by array length, so we can use bucket sort.
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(n)
    /// </summary>
    public int[] TopKFrequentBucketSort(int[] nums, int k)
    {
        // Count frequencies
        var frequency = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            frequency[num] = frequency.GetValueOrDefault(num, 0) + 1;
        }

        // Create buckets where index = frequency
        var buckets = new List<int>[nums.Length + 1];
        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<int>();
        }

        foreach (var kvp in frequency)
        {
            buckets[kvp.Value].Add(kvp.Key);
        }

        // Collect top K from highest frequency buckets
        var result = new List<int>();
        for (int freq = buckets.Length - 1; freq >= 0 && result.Count < k; freq--)
        {
            foreach (int num in buckets[freq])
            {
                result.Add(num);
                if (result.Count == k)
                    break;
            }
        }

        return result.ToArray();
    }

    /// <summary>
    /// QuickSelect approach: Partition around frequencies.
    /// Average O(n), worst case O(n^2).
    /// </summary>
    public int[] TopKFrequentQuickSelect(int[] nums, int k)
    {
        // Count frequencies
        var frequency = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            frequency[num] = frequency.GetValueOrDefault(num, 0) + 1;
        }

        var unique = frequency.Keys.ToArray();
        int n = unique.Length;

        // QuickSelect to find the kth most frequent
        QuickSelect(unique, frequency, 0, n - 1, n - k);

        // Return the top k elements
        return unique.Skip(n - k).ToArray();
    }

    private void QuickSelect(int[] arr, Dictionary<int, int> freq, int left, int right, int k)
    {
        if (left >= right)
            return;

        int pivotIndex = Partition(arr, freq, left, right);

        if (pivotIndex == k)
            return;
        else if (pivotIndex < k)
            QuickSelect(arr, freq, pivotIndex + 1, right, k);
        else
            QuickSelect(arr, freq, left, pivotIndex - 1, k);
    }

    private int Partition(int[] arr, Dictionary<int, int> freq, int left, int right)
    {
        int pivotFreq = freq[arr[right]];
        int i = left;

        for (int j = left; j < right; j++)
        {
            if (freq[arr[j]] < pivotFreq)
            {
                (arr[i], arr[j]) = (arr[j], arr[i]);
                i++;
            }
        }

        (arr[i], arr[right]) = (arr[right], arr[i]);
        return i;
    }
}

// Visual Walkthrough (Heap approach):
// nums = [1,1,1,2,2,3], k = 2
//
// Step 1: Count frequencies
// frequency = {1: 3, 2: 2, 3: 1}
//
// Step 2: Build min-heap of size K
// Process 1 (freq=3): heap = [(1, 3)]
// Process 2 (freq=2): heap = [(2, 2), (1, 3)]
// Process 3 (freq=1): heap size > k, compare
//   1 < 2 (min frequency in heap), so pop and add
//   heap = [(2, 2), (1, 3)] -> heap = [(2, 2), (1, 3)] (3's freq=1 is less, keep 1,2)
//   Actually: heap = [(3,1), (2,2), (1,3)] -> pop (3,1) -> heap = [(2,2), (1,3)]
//
// Step 3: Extract from heap
// Result: [1, 2]

// Test Cases:
// [1,1,1,2,2,3], k=2 -> [1,2]
// [1], k=1 -> [1]
// [1,2], k=2 -> [1,2]

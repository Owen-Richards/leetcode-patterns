// Find Peak Element (LeetCode #162)
// Pattern: Binary Search
// Difficulty: Medium
// Link: https://leetcode.com/problems/find-peak-element/

// Problem Statement:
// A peak element is an element that is strictly greater than its neighbors.
// Given an integer array nums, find a peak element and return its index.
// If the array contains multiple peaks, return the index to any of the peaks.
// You must write an algorithm that runs in O(log n) time.
// You may imagine that nums[-1] = nums[n] = -infinity.

// Example:
// Input: nums = [1,2,3,1]
// Output: 2
// Explanation: 3 is a peak element and your function should return index 2.

using System;

public class Solution
{
    /// <summary>
    /// Finds a peak element using binary search.
    /// Key insight: If mid is on an increasing slope, peak is to the right.
    ///              If mid is on a decreasing slope, peak is to the left.
    ///
    /// Time Complexity: O(log n)
    /// Space Complexity: O(1)
    /// </summary>
    public int FindPeakElement(int[] nums)
    {
        if (nums == null || nums.Length == 0)
            return -1;

        int left = 0;
        int right = nums.Length - 1;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] > nums[mid + 1])
            {
                // We're on descending slope, peak is at mid or to the left
                right = mid;
            }
            else
            {
                // We're on ascending slope, peak is to the right
                left = mid + 1;
            }
        }

        // left == right, pointing to a peak
        return left;
    }

    /// <summary>
    /// Alternative: Finds ALL peak elements (not O(log n), but useful for understanding)
    /// </summary>
    public int[] FindAllPeaks(int[] nums)
    {
        var peaks = new System.Collections.Generic.List<int>();

        if (nums == null || nums.Length == 0)
            return peaks.ToArray();

        for (int i = 0; i < nums.Length; i++)
        {
            bool leftOk = (i == 0) || (nums[i] > nums[i - 1]);
            bool rightOk = (i == nums.Length - 1) || (nums[i] > nums[i + 1]);

            if (leftOk && rightOk)
            {
                peaks.Add(i);
            }
        }

        return peaks.ToArray();
    }
}

// Visual Walkthrough:
// nums = [1, 2, 1, 3, 5, 6, 4]
//         0  1  2  3  4  5  6
//
// Step 1: left=0, right=6, mid=3
//         nums[3]=3, nums[4]=5
//         3 < 5, ascending slope -> peak to the right
//         left = 4
//
// Step 2: left=4, right=6, mid=5
//         nums[5]=6, nums[6]=4
//         6 > 4, descending slope -> peak at mid or left
//         right = 5
//
// Step 3: left=4, right=5, mid=4
//         nums[4]=5, nums[5]=6
//         5 < 6, ascending slope -> peak to the right
//         left = 5
//
// Step 4: left=5, right=5
//         Return 5 (nums[5]=6 is a peak)

// Why Binary Search Works:
// Key insight: nums[-1] = nums[n] = -infinity
// This means:
// - If nums[0] > nums[1], then nums[0] is a peak (greater than -inf and nums[1])
// - If nums[n-1] > nums[n-2], then nums[n-1] is a peak
// - If we're on an ascending slope at mid, there MUST be a peak to the right
//   (either we keep going up until the end, which is a peak, or we find a descent)
// - If we're on a descending slope, there MUST be a peak to the left
//   (including mid itself)

// Test Cases:
// [1,2,3,1] -> 2
// [1,2,1,3,5,6,4] -> 5 (or 1)
// [1] -> 0
// [1,2] -> 1
// [2,1] -> 0
// [1,2,3] -> 2

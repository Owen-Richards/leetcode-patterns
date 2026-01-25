// Search in Rotated Sorted Array (LeetCode #33)
// Pattern: Binary Search
// Difficulty: Medium
// Link: https://leetcode.com/problems/search-in-rotated-sorted-array/

// Problem Statement:
// There is an integer array nums sorted in ascending order (with distinct values).
// Prior to being passed to your function, nums is possibly rotated at an unknown pivot index k.
// Given the array nums after the possible rotation and an integer target,
// return the index of target if it is in nums, or -1 if it is not in nums.
// You must write an algorithm with O(log n) runtime complexity.

// Example:
// Input: nums = [4,5,6,7,0,1,2], target = 0
// Output: 4

using System;

public class Solution
{
    /// <summary>
    /// Searches for target in a rotated sorted array using modified binary search.
    /// Key insight: At least one half is always sorted.
    ///
    /// Time Complexity: O(log n)
    /// Space Complexity: O(1)
    /// </summary>
    public int Search(int[] nums, int target)
    {
        if (nums == null || nums.Length == 0)
            return -1;

        int left = 0;
        int right = nums.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
                return mid;

            // Determine which half is sorted
            if (nums[left] <= nums[mid])
            {
                // Left half is sorted
                if (target >= nums[left] && target < nums[mid])
                {
                    // Target is in left sorted half
                    right = mid - 1;
                }
                else
                {
                    // Target is in right half
                    left = mid + 1;
                }
            }
            else
            {
                // Right half is sorted
                if (target > nums[mid] && target <= nums[right])
                {
                    // Target is in right sorted half
                    left = mid + 1;
                }
                else
                {
                    // Target is in left half
                    right = mid - 1;
                }
            }
        }

        return -1;
    }

    /// <summary>
    /// Alternative approach: First find pivot, then binary search
    /// </summary>
    public int SearchWithPivot(int[] nums, int target)
    {
        if (nums == null || nums.Length == 0)
            return -1;

        int n = nums.Length;

        // Find the pivot (smallest element)
        int pivot = FindPivot(nums);

        // Determine which half to search
        if (pivot == 0 || target < nums[0])
        {
            // Search in right portion
            return BinarySearch(nums, pivot, n - 1, target);
        }
        else
        {
            // Search in left portion
            return BinarySearch(nums, 0, pivot - 1, target);
        }
    }

    private int FindPivot(int[] nums)
    {
        int left = 0;
        int right = nums.Length - 1;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] > nums[right])
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left;
    }

    private int BinarySearch(int[] nums, int left, int right, int target)
    {
        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
                return mid;
            else if (nums[mid] < target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}

// Visual Walkthrough:
// nums = [4, 5, 6, 7, 0, 1, 2], target = 0
//         0  1  2  3  4  5  6
//
// Step 1: left=0, right=6, mid=3
//         nums[mid]=7, nums[left]=4
//         4 <= 7, so left half [4,5,6,7] is sorted
//         Is 0 in [4,7)? No (0 < 4)
//         Move to right half: left=4
//
// Step 2: left=4, right=6, mid=5
//         nums[mid]=1, nums[left]=0
//         0 <= 1, so left half [0,1] is sorted
//         Is 0 in [0,1)? Yes!
//         Move right: right=4
//
// Step 3: left=4, right=4, mid=4
//         nums[mid]=0 == target
//         Return 4

// Key Insight:
// In a rotated sorted array, when we divide at mid:
// - At least one half is ALWAYS sorted
// - We can check if target is in the sorted half
// - If not, target must be in the other half

// Test Cases:
// [4,5,6,7,0,1,2], target=0 -> 4
// [4,5,6,7,0,1,2], target=3 -> -1
// [1], target=0 -> -1
// [1], target=1 -> 0
// [3,1], target=1 -> 1

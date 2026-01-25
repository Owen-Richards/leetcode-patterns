// Maximum Sum Subarray of Size K
// Pattern: Sliding Window (Fixed Size)
// Difficulty: Easy

// Problem Statement:
// Given an array of positive integers and a positive number k,
// find the maximum sum of any contiguous subarray of size k.

// Example:
// Input: [2, 1, 5, 1, 3, 2], k = 3
// Output: 9
// Explanation: Subarray [5, 1, 3] has the maximum sum of 9.

public class Solution
{
    /// <summary>
    /// Finds the maximum sum of any contiguous subarray of size k.
    /// Time Complexity: O(n) - single pass through the array
    /// Space Complexity: O(1) - only using variables
    /// </summary>
    public int MaxSumSubarray(int[] nums, int k)
    {
        if (nums == null || nums.Length < k || k <= 0)
            return 0;

        int windowSum = 0;
        int maxSum = 0;

        // Calculate sum of first window
        for (int i = 0; i < k; i++)
        {
            windowSum += nums[i];
        }
        maxSum = windowSum;

        // Slide the window: add new element, remove old element
        for (int i = k; i < nums.Length; i++)
        {
            windowSum += nums[i] - nums[i - k];  // Slide the window
            maxSum = Math.Max(maxSum, windowSum);
        }

        return maxSum;
    }

    /// <summary>
    /// Alternative: Returns the starting index of the max sum subarray
    /// </summary>
    public (int Sum, int StartIndex) MaxSumSubarrayWithIndex(int[] nums, int k)
    {
        if (nums == null || nums.Length < k || k <= 0)
            return (0, -1);

        int windowSum = 0;
        int maxSum = 0;
        int startIndex = 0;

        for (int i = 0; i < k; i++)
        {
            windowSum += nums[i];
        }
        maxSum = windowSum;

        for (int i = k; i < nums.Length; i++)
        {
            windowSum += nums[i] - nums[i - k];
            if (windowSum > maxSum)
            {
                maxSum = windowSum;
                startIndex = i - k + 1;
            }
        }

        return (maxSum, startIndex);
    }
}

// Test Cases:
// [2, 1, 5, 1, 3, 2], k=3 -> 9 (subarray [5, 1, 3])
// [2, 3, 4, 1, 5], k=2 -> 7 (subarray [3, 4])
// [1, 1, 1, 1, 1], k=3 -> 3
// [5], k=1 -> 5

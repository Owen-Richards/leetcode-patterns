// Two Sum II - Input Array Is Sorted (LeetCode #167)
// Pattern: Two Pointers (Converging)
// Difficulty: Medium
// Link: https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/

// Problem Statement:
// Given a 1-indexed array of integers numbers that is already sorted in non-decreasing order,
// find two numbers such that they add up to a specific target number.
// Return the indices of the two numbers (1-indexed) as an integer array [index1, index2].
// You may not use the same element twice.

// Example:
// Input: numbers = [2,7,11,15], target = 9
// Output: [1,2]
// Explanation: The sum of 2 and 7 is 9. Therefore, index1 = 1, index2 = 2.

using System;

public class Solution
{
    /// <summary>
    /// Finds two numbers that add up to target using two pointers.
    /// Since array is sorted, we can use converging pointers.
    ///
    /// Time Complexity: O(n) - single pass through the array
    /// Space Complexity: O(1) - only using pointers
    /// </summary>
    public int[] TwoSum(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            int sum = numbers[left] + numbers[right];

            if (sum == target)
            {
                // Return 1-indexed result
                return new int[] { left + 1, right + 1 };
            }
            else if (sum < target)
            {
                // Need larger sum, move left pointer right
                left++;
            }
            else
            {
                // Need smaller sum, move right pointer left
                right--;
            }
        }

        // No solution found (shouldn't happen per problem constraints)
        return new int[] { -1, -1 };
    }

    /// <summary>
    /// Alternative: Returns 0-indexed result (for use with other problems)
    /// </summary>
    public int[] TwoSumZeroIndexed(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            int sum = numbers[left] + numbers[right];

            if (sum == target)
            {
                return new int[] { left, right };
            }
            else if (sum < target)
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return new int[] { -1, -1 };
    }
}

// Visual Walkthrough:
// numbers = [2, 7, 11, 15], target = 9
//
// Step 1: left=0, right=3
//         sum = 2 + 15 = 17 > 9
//         Move right pointer left
//
// Step 2: left=0, right=2
//         sum = 2 + 11 = 13 > 9
//         Move right pointer left
//
// Step 3: left=0, right=1
//         sum = 2 + 7 = 9 == target
//         Return [1, 2] (1-indexed)

// Why Two Pointers Work Here:
// - Array is sorted in ascending order
// - If sum < target: moving left pointer right increases sum
// - If sum > target: moving right pointer left decreases sum
// - We never miss the answer because:
//   - If we move left past the answer, we would have found it
//   - If we move right past the answer, we would have found it

// Test Cases:
// [2, 7, 11, 15], target=9 -> [1, 2]
// [2, 3, 4], target=6 -> [1, 3]
// [-1, 0], target=-1 -> [1, 2]
// [1, 2, 3, 4, 4, 9, 56, 90], target=8 -> [4, 5]

// House Robber (LeetCode #198)
// Pattern: Dynamic Programming (Linear)
// Difficulty: Medium
// Link: https://leetcode.com/problems/house-robber/

// Problem Statement:
// You are a professional robber planning to rob houses along a street.
// Each house has a certain amount of money stashed. Adjacent houses have security
// systems connected - if two adjacent houses were broken into on the same night,
// the police will be alerted.
// Given an integer array nums representing the amount of money of each house,
// return the maximum amount of money you can rob tonight without alerting the police.

// Example:
// Input: nums = [2,7,9,3,1]
// Output: 12
// Explanation: Rob house 1 (money = 2), house 3 (money = 9) and house 5 (money = 1).
//              Total amount = 2 + 9 + 1 = 12.

using System;

public class Solution
{
    /// <summary>
    /// Bottom-up DP approach with O(n) space.
    /// dp[i] = maximum money that can be robbed from houses 0 to i
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(n)
    /// </summary>
    public int Rob(int[] nums)
    {
        if (nums == null || nums.Length == 0)
            return 0;

        if (nums.Length == 1)
            return nums[0];

        int n = nums.Length;
        int[] dp = new int[n];

        dp[0] = nums[0];
        dp[1] = Math.Max(nums[0], nums[1]);

        for (int i = 2; i < n; i++)
        {
            // Either skip this house (dp[i-1]) or rob it (dp[i-2] + nums[i])
            dp[i] = Math.Max(dp[i - 1], dp[i - 2] + nums[i]);
        }

        return dp[n - 1];
    }

    /// <summary>
    /// Space-optimized approach using only two variables.
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(1)
    /// </summary>
    public int RobOptimized(int[] nums)
    {
        if (nums == null || nums.Length == 0)
            return 0;

        if (nums.Length == 1)
            return nums[0];

        int prev2 = 0;              // Max money if we're 2 houses back
        int prev1 = 0;              // Max money if we're 1 house back

        foreach (int money in nums)
        {
            // Current max: either skip this house (prev1) or rob it (prev2 + money)
            int current = Math.Max(prev1, prev2 + money);
            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }

    /// <summary>
    /// Top-down (memoization) approach.
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(n)
    /// </summary>
    public int RobMemo(int[] nums)
    {
        if (nums == null || nums.Length == 0)
            return 0;

        int[] memo = new int[nums.Length];
        Array.Fill(memo, -1);
        return RobHelper(nums, nums.Length - 1, memo);
    }

    private int RobHelper(int[] nums, int i, int[] memo)
    {
        if (i < 0)
            return 0;

        if (memo[i] != -1)
            return memo[i];

        // Either rob this house or skip it
        int result = Math.Max(
            RobHelper(nums, i - 2, memo) + nums[i],  // Rob house i
            RobHelper(nums, i - 1, memo)              // Skip house i
        );

        memo[i] = result;
        return result;
    }

    /// <summary>
    /// House Robber II (LeetCode #213) - Houses in a circle.
    /// The first and last house are adjacent.
    ///
    /// Solution: Rob either houses[0..n-2] or houses[1..n-1]
    /// </summary>
    public int RobCircular(int[] nums)
    {
        if (nums == null || nums.Length == 0)
            return 0;

        if (nums.Length == 1)
            return nums[0];

        // Rob houses 0 to n-2 (excluding last)
        // OR rob houses 1 to n-1 (excluding first)
        return Math.Max(
            RobRange(nums, 0, nums.Length - 2),
            RobRange(nums, 1, nums.Length - 1)
        );
    }

    private int RobRange(int[] nums, int start, int end)
    {
        int prev2 = 0;
        int prev1 = 0;

        for (int i = start; i <= end; i++)
        {
            int current = Math.Max(prev1, prev2 + nums[i]);
            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }
}

// Visual Walkthrough:
// nums = [2, 7, 9, 3, 1]
// Index:  0  1  2  3  4
//
// State: dp[i] = max money robbing houses 0 to i
// Recurrence: dp[i] = max(dp[i-1], dp[i-2] + nums[i])
//   - Skip house i: dp[i-1]
//   - Rob house i: dp[i-2] + nums[i] (must skip house i-1)
//
// dp[0] = 2 (rob house 0)
// dp[1] = max(2, 7) = 7 (rob house 1)
// dp[2] = max(dp[1], dp[0] + 9) = max(7, 2+9) = 11 (rob houses 0 and 2)
// dp[3] = max(dp[2], dp[1] + 3) = max(11, 7+3) = 11 (same as dp[2])
// dp[4] = max(dp[3], dp[2] + 1) = max(11, 11+1) = 12 (rob houses 0, 2, 4)
//
// Answer: 12

// Test Cases:
// [1,2,3,1] -> 4 (rob house 0 and 2)
// [2,7,9,3,1] -> 12 (rob houses 0, 2, 4)
// [2,1,1,2] -> 4 (rob houses 0 and 3)
// [1] -> 1
// [] -> 0

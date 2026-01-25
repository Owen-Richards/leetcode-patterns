// Climbing Stairs (LeetCode #70)
// Pattern: Dynamic Programming (Linear)
// Difficulty: Easy
// Link: https://leetcode.com/problems/climbing-stairs/

// Problem Statement:
// You are climbing a staircase. It takes n steps to reach the top.
// Each time you can either climb 1 or 2 steps.
// In how many distinct ways can you climb to the top?

// Example:
// Input: n = 3
// Output: 3
// Explanation: 1+1+1, 1+2, 2+1

using System;
using System.Collections.Generic;

public class Solution
{
    /// <summary>
    /// Bottom-up DP approach with O(n) space.
    /// dp[i] = number of ways to reach step i
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(n)
    /// </summary>
    public int ClimbStairs(int n)
    {
        if (n <= 2)
            return n;

        int[] dp = new int[n + 1];
        dp[1] = 1;  // One way to reach step 1
        dp[2] = 2;  // Two ways to reach step 2 (1+1 or 2)

        for (int i = 3; i <= n; i++)
        {
            // To reach step i, we can come from step i-1 or step i-2
            dp[i] = dp[i - 1] + dp[i - 2];
        }

        return dp[n];
    }

    /// <summary>
    /// Space-optimized approach using only two variables.
    /// Since dp[i] only depends on dp[i-1] and dp[i-2].
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(1)
    /// </summary>
    public int ClimbStairsOptimized(int n)
    {
        if (n <= 2)
            return n;

        int prev2 = 1;  // Ways to reach step i-2
        int prev1 = 2;  // Ways to reach step i-1

        for (int i = 3; i <= n; i++)
        {
            int current = prev1 + prev2;
            prev2 = prev1;
            prev1 = current;
        }

        return prev1;
    }

    /// <summary>
    /// Top-down (memoization) approach.
    /// Recursive solution with caching.
    ///
    /// Time Complexity: O(n)
    /// Space Complexity: O(n) for memo + O(n) for recursion stack
    /// </summary>
    public int ClimbStairsMemo(int n)
    {
        var memo = new Dictionary<int, int>();
        return ClimbHelper(n, memo);
    }

    private int ClimbHelper(int n, Dictionary<int, int> memo)
    {
        if (n <= 2)
            return n;

        if (memo.ContainsKey(n))
            return memo[n];

        int result = ClimbHelper(n - 1, memo) + ClimbHelper(n - 2, memo);
        memo[n] = result;
        return result;
    }

    /// <summary>
    /// Generalized version: climb 1 to k steps at a time.
    /// </summary>
    public int ClimbStairsKSteps(int n, int k)
    {
        int[] dp = new int[n + 1];
        dp[0] = 1;  // One way to stay at step 0

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= k && j <= i; j++)
            {
                dp[i] += dp[i - j];
            }
        }

        return dp[n];
    }
}

// Visual Walkthrough:
// n = 5
//
// State definition: dp[i] = number of ways to reach step i
// Recurrence: dp[i] = dp[i-1] + dp[i-2]
// (we can reach step i from step i-1 with 1 step, or from step i-2 with 2 steps)
//
// Step 0: Starting point (not counted in dp)
// Step 1: dp[1] = 1 (only way: 1)
// Step 2: dp[2] = 2 (ways: 1+1, 2)
// Step 3: dp[3] = dp[2] + dp[1] = 2 + 1 = 3 (ways: 1+1+1, 1+2, 2+1)
// Step 4: dp[4] = dp[3] + dp[2] = 3 + 2 = 5
// Step 5: dp[5] = dp[4] + dp[3] = 5 + 3 = 8
//
// Answer: 8 ways to climb 5 stairs

// This is essentially the Fibonacci sequence!
// F(1) = 1, F(2) = 2, F(n) = F(n-1) + F(n-2)

// Test Cases:
// n=1 -> 1
// n=2 -> 2
// n=3 -> 3
// n=4 -> 5
// n=5 -> 8
// n=10 -> 89

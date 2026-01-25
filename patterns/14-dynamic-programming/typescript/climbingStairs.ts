// Climbing Stairs (LeetCode #70)
// Pattern: Dynamic Programming (Linear)
// Difficulty: Easy
// Link: https://leetcode.com/problems/climbing-stairs/

// Problem Statement:
// You are climbing a staircase. It takes n steps to reach the top.
// Each time you can either climb 1 or 2 steps.
// In how many distinct ways can you climb to the top?

/**
 * Bottom-up DP approach with O(n) space.
 * dp[i] = number of ways to reach step i
 *
 * Time Complexity: O(n)
 * Space Complexity: O(n)
 *
 * @param n - Number of steps
 * @returns Number of distinct ways to climb to the top
 */
function climbStairs(n: number): number {
  if (n <= 2) {
    return n;
  }

  const dp = new Array(n + 1).fill(0);
  dp[1] = 1; // One way to reach step 1
  dp[2] = 2; // Two ways to reach step 2 (1+1 or 2)

  for (let i = 3; i <= n; i++) {
    // To reach step i, we can come from step i-1 or step i-2
    dp[i] = dp[i - 1] + dp[i - 2];
  }

  return dp[n];
}

/**
 * Space-optimized approach using only two variables.
 * Since dp[i] only depends on dp[i-1] and dp[i-2].
 *
 * Time Complexity: O(n)
 * Space Complexity: O(1)
 *
 * @param n - Number of steps
 * @returns Number of distinct ways to climb to the top
 */
function climbStairsOptimized(n: number): number {
  if (n <= 2) {
    return n;
  }

  let prev2 = 1; // Ways to reach step i-2
  let prev1 = 2; // Ways to reach step i-1

  for (let i = 3; i <= n; i++) {
    const current = prev1 + prev2;
    prev2 = prev1;
    prev1 = current;
  }

  return prev1;
}

/**
 * Top-down (memoization) approach.
 * Recursive solution with caching.
 *
 * Time Complexity: O(n)
 * Space Complexity: O(n) for memo + O(n) for recursion stack
 *
 * @param n - Number of steps
 * @returns Number of distinct ways to climb to the top
 */
function climbStairsMemo(n: number): number {
  const memo = new Map<number, number>();

  function helper(steps: number): number {
    if (steps <= 2) {
      return steps;
    }

    if (memo.has(steps)) {
      return memo.get(steps)!;
    }

    const result = helper(steps - 1) + helper(steps - 2);
    memo.set(steps, result);
    return result;
  }

  return helper(n);
}

/**
 * Generalized version: climb 1 to k steps at a time.
 *
 * @param n - Number of steps
 * @param k - Maximum steps allowed at a time
 * @returns Number of distinct ways to climb to the top
 */
function climbStairsKSteps(n: number, k: number): number {
  const dp = new Array(n + 1).fill(0);
  dp[0] = 1; // One way to stay at step 0

  for (let i = 1; i <= n; i++) {
    for (let j = 1; j <= Math.min(k, i); j++) {
      dp[i] += dp[i - j];
    }
  }

  return dp[n];
}

// Test Cases
function runTests(): void {
  // Test case 1
  console.assert(climbStairs(1) === 1, "Test 1 failed");

  // Test case 2
  console.assert(climbStairs(2) === 2, "Test 2 failed");

  // Test case 3
  console.assert(climbStairs(3) === 3, "Test 3 failed");

  // Test case 4
  console.assert(climbStairs(5) === 8, "Test 4 failed");

  // Test case 5
  console.assert(climbStairs(10) === 89, "Test 5 failed");

  // Test optimized version
  console.assert(climbStairsOptimized(5) === 8, "Optimized test failed");

  // Test memoization version
  console.assert(climbStairsMemo(5) === 8, "Memo test failed");

  // Test generalized k steps (k=2 should match original)
  console.assert(climbStairsKSteps(5, 2) === 8, "K steps test failed");

  // Test k=3 (more options)
  console.assert(climbStairsKSteps(4, 3) === 7, "K=3 steps test failed");

  console.log("All test cases passed!");
}

runTests();

export { climbStairs, climbStairsOptimized, climbStairsMemo, climbStairsKSteps };

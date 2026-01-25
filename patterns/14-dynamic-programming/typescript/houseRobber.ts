// House Robber (LeetCode #198)
// Pattern: Dynamic Programming (Linear)
// Difficulty: Medium
// Link: https://leetcode.com/problems/house-robber/

// Problem Statement:
// Rob houses along a street without robbing adjacent houses.
// Return the maximum amount of money you can rob.

/**
 * Bottom-up DP approach with O(n) space.
 * dp[i] = maximum money that can be robbed from houses 0 to i
 *
 * Time Complexity: O(n)
 * Space Complexity: O(n)
 *
 * @param nums - Amount of money in each house
 * @returns Maximum amount that can be robbed
 */
function rob(nums: number[]): number {
  if (!nums || nums.length === 0) {
    return 0;
  }

  if (nums.length === 1) {
    return nums[0];
  }

  const n = nums.length;
  const dp = new Array(n).fill(0);

  dp[0] = nums[0];
  dp[1] = Math.max(nums[0], nums[1]);

  for (let i = 2; i < n; i++) {
    // Either skip this house (dp[i-1]) or rob it (dp[i-2] + nums[i])
    dp[i] = Math.max(dp[i - 1], dp[i - 2] + nums[i]);
  }

  return dp[n - 1];
}

/**
 * Space-optimized approach using only two variables.
 *
 * Time Complexity: O(n)
 * Space Complexity: O(1)
 *
 * @param nums - Amount of money in each house
 * @returns Maximum amount that can be robbed
 */
function robOptimized(nums: number[]): number {
  if (!nums || nums.length === 0) {
    return 0;
  }

  let prev2 = 0; // Max money if we're 2 houses back
  let prev1 = 0; // Max money if we're 1 house back

  for (const money of nums) {
    // Current max: either skip this house (prev1) or rob it (prev2 + money)
    const current = Math.max(prev1, prev2 + money);
    prev2 = prev1;
    prev1 = current;
  }

  return prev1;
}

/**
 * Top-down (memoization) approach.
 *
 * Time Complexity: O(n)
 * Space Complexity: O(n)
 *
 * @param nums - Amount of money in each house
 * @returns Maximum amount that can be robbed
 */
function robMemo(nums: number[]): number {
  if (!nums || nums.length === 0) {
    return 0;
  }

  const memo = new Map<number, number>();

  function helper(i: number): number {
    if (i < 0) {
      return 0;
    }

    if (memo.has(i)) {
      return memo.get(i)!;
    }

    // Either rob this house or skip it
    const result = Math.max(helper(i - 2) + nums[i], helper(i - 1));

    memo.set(i, result);
    return result;
  }

  return helper(nums.length - 1);
}

/**
 * House Robber II (LeetCode #213) - Houses in a circle.
 * The first and last house are adjacent.
 *
 * Solution: Rob either houses[0..n-2] or houses[1..n-1]
 *
 * @param nums - Amount of money in each house (circular)
 * @returns Maximum amount that can be robbed
 */
function robCircular(nums: number[]): number {
  if (!nums || nums.length === 0) {
    return 0;
  }

  if (nums.length === 1) {
    return nums[0];
  }

  function robRange(start: number, end: number): number {
    let prev2 = 0;
    let prev1 = 0;

    for (let i = start; i <= end; i++) {
      const current = Math.max(prev1, prev2 + nums[i]);
      prev2 = prev1;
      prev1 = current;
    }

    return prev1;
  }

  // Rob houses 0 to n-2 (excluding last)
  // OR rob houses 1 to n-1 (excluding first)
  return Math.max(robRange(0, nums.length - 2), robRange(1, nums.length - 1));
}

// Test Cases
function runTests(): void {
  // Test case 1
  console.assert(rob([1, 2, 3, 1]) === 4, "Test 1 failed");

  // Test case 2
  console.assert(rob([2, 7, 9, 3, 1]) === 12, "Test 2 failed");

  // Test case 3
  console.assert(rob([2, 1, 1, 2]) === 4, "Test 3 failed");

  // Test case 4: Single house
  console.assert(rob([1]) === 1, "Test 4 failed");

  // Test case 5: Empty
  console.assert(rob([]) === 0, "Test 5 failed");

  // Test optimized version
  console.assert(robOptimized([2, 7, 9, 3, 1]) === 12, "Optimized test failed");

  // Test memoization version
  console.assert(robMemo([2, 7, 9, 3, 1]) === 12, "Memo test failed");

  // Test circular version (House Robber II)
  console.assert(robCircular([2, 3, 2]) === 3, "Circular test 1 failed");
  console.assert(robCircular([1, 2, 3, 1]) === 4, "Circular test 2 failed");

  console.log("All test cases passed!");
}

runTests();

export { rob, robOptimized, robMemo, robCircular };

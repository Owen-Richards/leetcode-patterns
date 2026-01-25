// Two Sum II - Input Array Is Sorted (LeetCode #167)
// Pattern: Two Pointers (Converging)
// Difficulty: Medium
// Link: https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/

// Problem Statement:
// Given a 1-indexed array of integers numbers that is already sorted in non-decreasing order,
// find two numbers such that they add up to a specific target number.

/**
 * Finds two numbers that add up to target using two pointers.
 * Since array is sorted, we can use converging pointers.
 *
 * Time Complexity: O(n) - single pass through the array
 * Space Complexity: O(1) - only using pointers
 *
 * @param numbers - Sorted array of integers
 * @param target - Target sum to find
 * @returns 1-indexed positions of two numbers that sum to target
 */
function twoSum(numbers: number[], target: number): number[] {
  let left = 0;
  let right = numbers.length - 1;

  while (left < right) {
    const sum = numbers[left] + numbers[right];

    if (sum === target) {
      // Return 1-indexed result
      return [left + 1, right + 1];
    } else if (sum < target) {
      // Need larger sum, move left pointer right
      left++;
    } else {
      // Need smaller sum, move right pointer left
      right--;
    }
  }

  // No solution found (shouldn't happen per problem constraints)
  return [-1, -1];
}

/**
 * Alternative: Returns 0-indexed result (for use with other problems)
 *
 * @param numbers - Sorted array of integers
 * @param target - Target sum to find
 * @returns 0-indexed positions of two numbers that sum to target
 */
function twoSumZeroIndexed(numbers: number[], target: number): number[] {
  let left = 0;
  let right = numbers.length - 1;

  while (left < right) {
    const sum = numbers[left] + numbers[right];

    if (sum === target) {
      return [left, right];
    } else if (sum < target) {
      left++;
    } else {
      right--;
    }
  }

  return [-1, -1];
}

// Test Cases
function runTests(): void {
  // Helper to compare arrays
  const arraysEqual = (a: number[], b: number[]): boolean =>
    a.length === b.length && a.every((val, idx) => val === b[idx]);

  // Test case 1: Normal case
  console.assert(
    arraysEqual(twoSum([2, 7, 11, 15], 9), [1, 2]),
    "Test 1 failed"
  );

  // Test case 2: Three elements
  console.assert(arraysEqual(twoSum([2, 3, 4], 6), [1, 3]), "Test 2 failed");

  // Test case 3: Negative numbers
  console.assert(arraysEqual(twoSum([-1, 0], -1), [1, 2]), "Test 3 failed");

  // Test case 4: Duplicates
  console.assert(
    arraysEqual(twoSum([1, 2, 3, 4, 4, 9, 56, 90], 8), [4, 5]),
    "Test 4 failed"
  );

  // Test case 5: Two elements
  console.assert(arraysEqual(twoSum([5, 25], 30), [1, 2]), "Test 5 failed");

  console.log("All test cases passed!");
}

runTests();

export { twoSum, twoSumZeroIndexed };

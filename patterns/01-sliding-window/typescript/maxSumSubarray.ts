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

/**
 * Finds the maximum sum of any contiguous subarray of size k.
 *
 * Time Complexity: O(n) - single pass through the array
 * Space Complexity: O(1) - only using variables
 *
 * @param nums - Array of positive integers
 * @param k - Size of the subarray
 * @returns Maximum sum of any contiguous subarray of size k
 */
function maxSumSubarray(nums: number[], k: number): number {
  if (!nums || nums.length < k || k <= 0) {
    return 0;
  }

  // Calculate sum of first window
  let windowSum = 0;
  for (let i = 0; i < k; i++) {
    windowSum += nums[i];
  }
  let maxSum = windowSum;

  // Slide the window: add new element, remove old element
  for (let i = k; i < nums.length; i++) {
    windowSum += nums[i] - nums[i - k]; // Slide the window
    maxSum = Math.max(maxSum, windowSum);
  }

  return maxSum;
}

/**
 * Alternative: Returns both the max sum and starting index of the subarray.
 *
 * @param nums - Array of positive integers
 * @param k - Size of the subarray
 * @returns Object containing sum and startIndex
 */
function maxSumSubarrayWithIndex(
  nums: number[],
  k: number
): { sum: number; startIndex: number } {
  if (!nums || nums.length < k || k <= 0) {
    return { sum: 0, startIndex: -1 };
  }

  let windowSum = 0;
  for (let i = 0; i < k; i++) {
    windowSum += nums[i];
  }
  let maxSum = windowSum;
  let startIndex = 0;

  for (let i = k; i < nums.length; i++) {
    windowSum += nums[i] - nums[i - k];
    if (windowSum > maxSum) {
      maxSum = windowSum;
      startIndex = i - k + 1;
    }
  }

  return { sum: maxSum, startIndex };
}

// Test Cases
function runTests(): void {
  // Test case 1: Normal case
  console.assert(maxSumSubarray([2, 1, 5, 1, 3, 2], 3) === 9, "Test 1 failed");

  // Test case 2: Different k
  console.assert(maxSumSubarray([2, 3, 4, 1, 5], 2) === 7, "Test 2 failed");

  // Test case 3: All same elements
  console.assert(maxSumSubarray([1, 1, 1, 1, 1], 3) === 3, "Test 3 failed");

  // Test case 4: Single element
  console.assert(maxSumSubarray([5], 1) === 5, "Test 4 failed");

  // Test case 5: k equals array length
  console.assert(maxSumSubarray([1, 2, 3], 3) === 6, "Test 5 failed");

  // Test with index
  const result = maxSumSubarrayWithIndex([2, 1, 5, 1, 3, 2], 3);
  console.assert(result.sum === 9 && result.startIndex === 2, "Test 6 failed");

  console.log("All test cases passed!");
}

runTests();

export { maxSumSubarray, maxSumSubarrayWithIndex };

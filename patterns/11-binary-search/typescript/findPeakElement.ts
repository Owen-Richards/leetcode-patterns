// Find Peak Element (LeetCode #162)
// Pattern: Binary Search
// Difficulty: Medium
// Link: https://leetcode.com/problems/find-peak-element/

// Problem Statement:
// A peak element is strictly greater than its neighbors.
// Find a peak and return its index. O(log n) required.

/**
 * Finds a peak element using binary search.
 * Key insight: If mid is on an increasing slope, peak is to the right.
 *              If mid is on a decreasing slope, peak is to the left.
 *
 * Time Complexity: O(log n)
 * Space Complexity: O(1)
 *
 * @param nums - Array of integers
 * @returns Index of a peak element
 */
function findPeakElement(nums: number[]): number {
  if (!nums || nums.length === 0) {
    return -1;
  }

  let left = 0;
  let right = nums.length - 1;

  while (left < right) {
    const mid = left + Math.floor((right - left) / 2);

    if (nums[mid] > nums[mid + 1]) {
      // We're on descending slope, peak is at mid or to the left
      right = mid;
    } else {
      // We're on ascending slope, peak is to the right
      left = mid + 1;
    }
  }

  // left === right, pointing to a peak
  return left;
}

/**
 * Alternative: Finds ALL peak elements (O(n), useful for understanding).
 *
 * @param nums - Array of integers
 * @returns Array of indices of all peak elements
 */
function findAllPeaks(nums: number[]): number[] {
  if (!nums || nums.length === 0) {
    return [];
  }

  const peaks: number[] = [];
  const n = nums.length;

  for (let i = 0; i < n; i++) {
    const leftOk = i === 0 || nums[i] > nums[i - 1];
    const rightOk = i === n - 1 || nums[i] > nums[i + 1];

    if (leftOk && rightOk) {
      peaks.push(i);
    }
  }

  return peaks;
}

// Test Cases
function runTests(): void {
  // Test case 1: Normal case
  console.assert(findPeakElement([1, 2, 3, 1]) === 2, "Test 1 failed");

  // Test case 2: Multiple peaks
  const result = findPeakElement([1, 2, 1, 3, 5, 6, 4]);
  console.assert(result === 1 || result === 5, "Test 2 failed");

  // Test case 3: Single element
  console.assert(findPeakElement([1]) === 0, "Test 3 failed");

  // Test case 4: Two elements, ascending
  console.assert(findPeakElement([1, 2]) === 1, "Test 4 failed");

  // Test case 5: Two elements, descending
  console.assert(findPeakElement([2, 1]) === 0, "Test 5 failed");

  // Test case 6: Ascending array
  console.assert(findPeakElement([1, 2, 3]) === 2, "Test 6 failed");

  // Test find all peaks
  const allPeaks = findAllPeaks([1, 2, 1, 3, 5, 6, 4]);
  console.assert(
    allPeaks.length === 2 && allPeaks[0] === 1 && allPeaks[1] === 5,
    "All peaks test failed"
  );

  console.log("All test cases passed!");
}

runTests();

export { findPeakElement, findAllPeaks };

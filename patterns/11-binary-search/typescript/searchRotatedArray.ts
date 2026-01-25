// Search in Rotated Sorted Array (LeetCode #33)
// Pattern: Binary Search
// Difficulty: Medium
// Link: https://leetcode.com/problems/search-in-rotated-sorted-array/

// Problem Statement:
// Given a rotated sorted array nums and a target, return the index of target or -1.

/**
 * Searches for target in a rotated sorted array using modified binary search.
 * Key insight: At least one half is always sorted.
 *
 * Time Complexity: O(log n)
 * Space Complexity: O(1)
 *
 * @param nums - Rotated sorted array
 * @param target - Value to find
 * @returns Index of target or -1 if not found
 */
function search(nums: number[], target: number): number {
  if (!nums || nums.length === 0) {
    return -1;
  }

  let left = 0;
  let right = nums.length - 1;

  while (left <= right) {
    const mid = left + Math.floor((right - left) / 2);

    if (nums[mid] === target) {
      return mid;
    }

    // Determine which half is sorted
    if (nums[left] <= nums[mid]) {
      // Left half is sorted
      if (nums[left] <= target && target < nums[mid]) {
        // Target is in left sorted half
        right = mid - 1;
      } else {
        // Target is in right half
        left = mid + 1;
      }
    } else {
      // Right half is sorted
      if (nums[mid] < target && target <= nums[right]) {
        // Target is in right sorted half
        left = mid + 1;
      } else {
        // Target is in left half
        right = mid - 1;
      }
    }
  }

  return -1;
}

/**
 * Alternative approach: First find pivot, then binary search.
 *
 * @param nums - Rotated sorted array
 * @param target - Value to find
 * @returns Index of target or -1 if not found
 */
function searchWithPivot(nums: number[], target: number): number {
  if (!nums || nums.length === 0) {
    return -1;
  }

  const n = nums.length;

  // Find the pivot (smallest element)
  const pivot = findPivot(nums);

  // Determine which half to search
  if (pivot === 0 || target < nums[0]) {
    // Search in right portion
    return binarySearch(nums, pivot, n - 1, target);
  } else {
    // Search in left portion
    return binarySearch(nums, 0, pivot - 1, target);
  }
}

/**
 * Finds the index of the smallest element (rotation point).
 */
function findPivot(nums: number[]): number {
  let left = 0;
  let right = nums.length - 1;

  while (left < right) {
    const mid = left + Math.floor((right - left) / 2);

    if (nums[mid] > nums[right]) {
      left = mid + 1;
    } else {
      right = mid;
    }
  }

  return left;
}

/**
 * Standard binary search within a range.
 */
function binarySearch(
  nums: number[],
  left: number,
  right: number,
  target: number
): number {
  while (left <= right) {
    const mid = left + Math.floor((right - left) / 2);

    if (nums[mid] === target) {
      return mid;
    } else if (nums[mid] < target) {
      left = mid + 1;
    } else {
      right = mid - 1;
    }
  }

  return -1;
}

// Test Cases
function runTests(): void {
  // Test case 1: Normal case
  console.assert(search([4, 5, 6, 7, 0, 1, 2], 0) === 4, "Test 1 failed");

  // Test case 2: Target not found
  console.assert(search([4, 5, 6, 7, 0, 1, 2], 3) === -1, "Test 2 failed");

  // Test case 3: Single element, not found
  console.assert(search([1], 0) === -1, "Test 3 failed");

  // Test case 4: Single element, found
  console.assert(search([1], 1) === 0, "Test 4 failed");

  // Test case 5: Two elements
  console.assert(search([3, 1], 1) === 1, "Test 5 failed");

  // Test case 6: No rotation
  console.assert(search([1, 2, 3, 4, 5], 3) === 2, "Test 6 failed");

  // Test with pivot approach
  console.assert(
    searchWithPivot([4, 5, 6, 7, 0, 1, 2], 0) === 4,
    "Pivot test failed"
  );

  console.log("All test cases passed!");
}

runTests();

export { search, searchWithPivot };

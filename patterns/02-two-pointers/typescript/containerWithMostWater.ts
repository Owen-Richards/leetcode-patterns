// Container With Most Water (LeetCode #11)
// Pattern: Two Pointers (Converging)
// Difficulty: Medium
// Link: https://leetcode.com/problems/container-with-most-water/

// Problem Statement:
// Find two lines that together with the x-axis form a container that contains the most water.

/**
 * Finds the maximum area container using two pointers.
 * Key insight: Always move the pointer with the smaller height.
 *
 * Time Complexity: O(n) - single pass
 * Space Complexity: O(1) - only using pointers
 *
 * @param height - Array of line heights
 * @returns Maximum water area
 */
function maxArea(height: number[]): number {
  let maxWater = 0;
  let left = 0;
  let right = height.length - 1;

  while (left < right) {
    // Calculate current area
    const width = right - left;
    const minHeight = Math.min(height[left], height[right]);
    const currentArea = width * minHeight;

    // Update max area
    maxWater = Math.max(maxWater, currentArea);

    // Move the pointer with smaller height
    if (height[left] < height[right]) {
      left++;
    } else {
      right--;
    }
  }

  return maxWater;
}

/**
 * Alternative: Returns both the max area and the indices.
 *
 * @param height - Array of line heights
 * @returns Object with area, leftIndex, and rightIndex
 */
function maxAreaWithIndices(height: number[]): {
  area: number;
  leftIndex: number;
  rightIndex: number;
} {
  let maxWater = 0;
  let maxLeft = 0;
  let maxRight = 0;
  let left = 0;
  let right = height.length - 1;

  while (left < right) {
    const width = right - left;
    const minHeight = Math.min(height[left], height[right]);
    const currentArea = width * minHeight;

    if (currentArea > maxWater) {
      maxWater = currentArea;
      maxLeft = left;
      maxRight = right;
    }

    if (height[left] < height[right]) {
      left++;
    } else {
      right--;
    }
  }

  return { area: maxWater, leftIndex: maxLeft, rightIndex: maxRight };
}

// Test Cases
function runTests(): void {
  // Test case 1: Example from problem
  console.assert(
    maxArea([1, 8, 6, 2, 5, 4, 8, 3, 7]) === 49,
    "Test 1 failed"
  );

  // Test case 2: Two elements
  console.assert(maxArea([1, 1]) === 1, "Test 2 failed");

  // Test case 3: Symmetric
  console.assert(maxArea([4, 3, 2, 1, 4]) === 16, "Test 3 failed");

  // Test case 4: Small array
  console.assert(maxArea([1, 2, 1]) === 2, "Test 4 failed");

  // Test with indices
  const result = maxAreaWithIndices([1, 8, 6, 2, 5, 4, 8, 3, 7]);
  console.assert(
    result.area === 49 && result.leftIndex === 1 && result.rightIndex === 8,
    "Test 5 failed"
  );

  console.log("All test cases passed!");
}

runTests();

export { maxArea, maxAreaWithIndices };

# Container With Most Water (LeetCode #11)
# Pattern: Two Pointers (Converging)
# Difficulty: Medium
# Link: https://leetcode.com/problems/container-with-most-water/

# Problem Statement:
# Find two lines that together with the x-axis form a container that contains the most water.

from typing import List, Tuple


def max_area(height: List[int]) -> int:
    """
    Finds the maximum area container using two pointers.
    Key insight: Always move the pointer with the smaller height.

    Time Complexity: O(n) - single pass
    Space Complexity: O(1) - only using pointers

    Args:
        height: Array of line heights

    Returns:
        Maximum water area
    """
    max_water = 0
    left = 0
    right = len(height) - 1

    while left < right:
        # Calculate current area
        width = right - left
        min_height = min(height[left], height[right])
        current_area = width * min_height

        # Update max area
        max_water = max(max_water, current_area)

        # Move the pointer with smaller height
        if height[left] < height[right]:
            left += 1
        else:
            right -= 1

    return max_water


def max_area_with_indices(height: List[int]) -> Tuple[int, int, int]:
    """
    Alternative: Returns both the max area and the indices.

    Args:
        height: Array of line heights

    Returns:
        Tuple of (area, left_index, right_index)
    """
    max_water = 0
    max_left = 0
    max_right = 0
    left = 0
    right = len(height) - 1

    while left < right:
        width = right - left
        min_height = min(height[left], height[right])
        current_area = width * min_height

        if current_area > max_water:
            max_water = current_area
            max_left = left
            max_right = right

        if height[left] < height[right]:
            left += 1
        else:
            right -= 1

    return (max_water, max_left, max_right)


# Visual Walkthrough:
# height = [1, 8, 6, 2, 5, 4, 8, 3, 7]
#           0  1  2  3  4  5  6  7  8
#
# Step 1: left=0, right=8
#         Area = min(1,7) * 8 = 8
#         height[0]=1 < height[8]=7, move left
#
# Step 2: left=1, right=8
#         Area = min(8,7) * 7 = 49 <-- Maximum!
#         height[1]=8 > height[8]=7, move right
#
# ...continues until left >= right


# Test Cases
if __name__ == "__main__":
    # Test case 1: Example from problem
    assert max_area([1, 8, 6, 2, 5, 4, 8, 3, 7]) == 49

    # Test case 2: Two elements
    assert max_area([1, 1]) == 1

    # Test case 3: Symmetric
    assert max_area([4, 3, 2, 1, 4]) == 16

    # Test case 4: Small array
    assert max_area([1, 2, 1]) == 2

    # Test with indices
    result = max_area_with_indices([1, 8, 6, 2, 5, 4, 8, 3, 7])
    assert result == (49, 1, 8)

    print("All test cases passed!")

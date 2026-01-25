// Container With Most Water (LeetCode #11)
// Pattern: Two Pointers (Converging)
// Difficulty: Medium
// Link: https://leetcode.com/problems/container-with-most-water/

// Problem Statement:
// You are given an integer array height of length n. There are n vertical lines
// drawn such that the two endpoints of the ith line are (i, 0) and (i, height[i]).
// Find two lines that together with the x-axis form a container that contains the most water.
// Return the maximum amount of water a container can store.

// Example:
// Input: height = [1,8,6,2,5,4,8,3,7]
// Output: 49
// Explanation: The lines at index 1 and 8 form a container with area = min(8,7) * (8-1) = 49

using System;

public class Solution
{
    /// <summary>
    /// Finds the maximum area container using two pointers.
    /// Key insight: Always move the pointer with the smaller height.
    ///
    /// Time Complexity: O(n) - single pass
    /// Space Complexity: O(1) - only using pointers
    /// </summary>
    public int MaxArea(int[] height)
    {
        int maxArea = 0;
        int left = 0;
        int right = height.Length - 1;

        while (left < right)
        {
            // Calculate current area
            int width = right - left;
            int minHeight = Math.Min(height[left], height[right]);
            int currentArea = width * minHeight;

            // Update max area
            maxArea = Math.Max(maxArea, currentArea);

            // Move the pointer with smaller height
            // Reasoning: Moving the taller one can only decrease or maintain the area
            //            because the width decreases and height is limited by the shorter line
            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return maxArea;
    }

    /// <summary>
    /// Alternative: Returns both the max area and the indices
    /// </summary>
    public (int Area, int Left, int Right) MaxAreaWithIndices(int[] height)
    {
        int maxArea = 0;
        int maxLeft = 0;
        int maxRight = 0;
        int left = 0;
        int right = height.Length - 1;

        while (left < right)
        {
            int width = right - left;
            int minHeight = Math.Min(height[left], height[right]);
            int currentArea = width * minHeight;

            if (currentArea > maxArea)
            {
                maxArea = currentArea;
                maxLeft = left;
                maxRight = right;
            }

            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return (maxArea, maxLeft, maxRight);
    }
}

// Visual Walkthrough:
// height = [1, 8, 6, 2, 5, 4, 8, 3, 7]
//           0  1  2  3  4  5  6  7  8
//
// Step 1: left=0, right=8
//         |                          |
//         1  8  6  2  5  4  8  3  7
//         ^                       ^
//         Area = min(1,7) * 8 = 8
//         height[0]=1 < height[8]=7, move left
//
// Step 2: left=1, right=8
//            8        8     7
//            |        |     |
//         1  |  6  2  5  4  |  3  |
//            ^                    ^
//         Area = min(8,7) * 7 = 49
//         height[1]=8 > height[8]=7, move right
//
// Step 3: left=1, right=7
//         Area = min(8,3) * 6 = 18
//         ...continues...
//
// Maximum Area = 49 (between indices 1 and 8)

// Why Moving Shorter Pointer Works:
// - Area = min(left_height, right_height) * width
// - When we move a pointer, width decreases by 1
// - If we move the taller pointer: height can only stay same or decrease
// - If we move the shorter pointer: height might increase
// - So we should always move the shorter pointer for a chance at larger area

// Test Cases:
// [1,8,6,2,5,4,8,3,7] -> 49
// [1,1] -> 1
// [4,3,2,1,4] -> 16
// [1,2,1] -> 2

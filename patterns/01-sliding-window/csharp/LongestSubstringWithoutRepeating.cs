// Longest Substring Without Repeating Characters (LeetCode #3)
// Pattern: Sliding Window (Dynamic Size)
// Difficulty: Medium
// Link: https://leetcode.com/problems/longest-substring-without-repeating-characters/

// Problem Statement:
// Given a string s, find the length of the longest substring without repeating characters.

// Example 1:
// Input: s = "abcabcbb"
// Output: 3
// Explanation: The answer is "abc", with the length of 3.

// Example 2:
// Input: s = "bbbbb"
// Output: 1
// Explanation: The answer is "b", with the length of 1.

// Example 3:
// Input: s = "pwwkew"
// Output: 3
// Explanation: The answer is "wke", with the length of 3.

using System;
using System.Collections.Generic;

public class Solution
{
    /// <summary>
    /// Finds the length of the longest substring without repeating characters.
    /// Uses a HashSet to track characters in the current window.
    ///
    /// Time Complexity: O(n) - each character is visited at most twice
    /// Space Complexity: O(min(m, n)) - where m is the character set size
    /// </summary>
    public int LengthOfLongestSubstring(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;

        var charSet = new HashSet<char>();
        int maxLength = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            // Shrink window while we have a duplicate
            while (charSet.Contains(s[right]))
            {
                charSet.Remove(s[left]);
                left++;
            }

            // Add current character to the window
            charSet.Add(s[right]);

            // Update maximum length
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }

    /// <summary>
    /// Optimized version using HashMap to jump directly to the right position.
    /// Instead of shrinking one by one, we jump past the duplicate.
    ///
    /// Time Complexity: O(n) - single pass
    /// Space Complexity: O(min(m, n)) - where m is the character set size
    /// </summary>
    public int LengthOfLongestSubstringOptimized(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;

        // Map character to its last seen index + 1 (next valid start position)
        var charIndex = new Dictionary<char, int>();
        int maxLength = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];

            // If we've seen this character and it's in our current window
            if (charIndex.ContainsKey(c) && charIndex[c] >= left)
            {
                // Move left pointer past the previous occurrence
                left = charIndex[c] + 1;
            }

            // Update the character's position
            charIndex[c] = right;

            // Update maximum length
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }

    /// <summary>
    /// Returns the actual longest substring (not just the length).
    /// </summary>
    public string LongestSubstringWithoutRepeating(string s)
    {
        if (string.IsNullOrEmpty(s))
            return "";

        var charIndex = new Dictionary<char, int>();
        int maxLength = 0;
        int maxStart = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];

            if (charIndex.ContainsKey(c) && charIndex[c] >= left)
            {
                left = charIndex[c] + 1;
            }

            charIndex[c] = right;

            if (right - left + 1 > maxLength)
            {
                maxLength = right - left + 1;
                maxStart = left;
            }
        }

        return s.Substring(maxStart, maxLength);
    }
}

// Visual Walkthrough:
// s = "abcabcbb"
//
// right=0: 'a' -> charSet={a}, window="a", maxLength=1
// right=1: 'b' -> charSet={a,b}, window="ab", maxLength=2
// right=2: 'c' -> charSet={a,b,c}, window="abc", maxLength=3
// right=3: 'a' -> duplicate! shrink until 'a' removed
//          -> charSet={b,c,a}, window="bca", maxLength=3
// right=4: 'b' -> duplicate! shrink
//          -> charSet={c,a,b}, window="cab", maxLength=3
// right=5: 'c' -> duplicate! shrink
//          -> charSet={a,b,c}, window="abc", maxLength=3
// right=6: 'b' -> duplicate! shrink
//          -> charSet={c,b}, window="cb", maxLength=3
// right=7: 'b' -> duplicate! shrink
//          -> charSet={b}, window="b", maxLength=3

// Test Cases:
// "abcabcbb" -> 3
// "bbbbb" -> 1
// "pwwkew" -> 3
// "" -> 0
// " " -> 1
// "dvdf" -> 3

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

/**
 * Finds the length of the longest substring without repeating characters.
 * Uses a Set to track characters in the current window.
 *
 * Time Complexity: O(n) - each character is visited at most twice
 * Space Complexity: O(min(m, n)) - where m is the character set size
 *
 * @param s - Input string
 * @returns Length of the longest substring without repeating characters
 */
function lengthOfLongestSubstring(s: string): number {
  if (!s || s.length === 0) {
    return 0;
  }

  const charSet = new Set<string>();
  let maxLength = 0;
  let left = 0;

  for (let right = 0; right < s.length; right++) {
    // Shrink window while we have a duplicate
    while (charSet.has(s[right])) {
      charSet.delete(s[left]);
      left++;
    }

    // Add current character to the window
    charSet.add(s[right]);

    // Update maximum length
    maxLength = Math.max(maxLength, right - left + 1);
  }

  return maxLength;
}

/**
 * Optimized version using Map to jump directly to the right position.
 * Instead of shrinking one by one, we jump past the duplicate.
 *
 * Time Complexity: O(n) - single pass
 * Space Complexity: O(min(m, n)) - where m is the character set size
 *
 * @param s - Input string
 * @returns Length of the longest substring without repeating characters
 */
function lengthOfLongestSubstringOptimized(s: string): number {
  if (!s || s.length === 0) {
    return 0;
  }

  // Map character to its last seen index
  const charIndex = new Map<string, number>();
  let maxLength = 0;
  let left = 0;

  for (let right = 0; right < s.length; right++) {
    const char = s[right];

    // If we've seen this character and it's in our current window
    if (charIndex.has(char) && charIndex.get(char)! >= left) {
      // Move left pointer past the previous occurrence
      left = charIndex.get(char)! + 1;
    }

    // Update the character's position
    charIndex.set(char, right);

    // Update maximum length
    maxLength = Math.max(maxLength, right - left + 1);
  }

  return maxLength;
}

/**
 * Returns the actual longest substring (not just the length).
 *
 * @param s - Input string
 * @returns The longest substring without repeating characters
 */
function longestSubstringWithoutRepeating(s: string): string {
  if (!s || s.length === 0) {
    return "";
  }

  const charIndex = new Map<string, number>();
  let maxLength = 0;
  let maxStart = 0;
  let left = 0;

  for (let right = 0; right < s.length; right++) {
    const char = s[right];

    if (charIndex.has(char) && charIndex.get(char)! >= left) {
      left = charIndex.get(char)! + 1;
    }

    charIndex.set(char, right);

    if (right - left + 1 > maxLength) {
      maxLength = right - left + 1;
      maxStart = left;
    }
  }

  return s.substring(maxStart, maxStart + maxLength);
}

// Test Cases
function runTests(): void {
  // Test case 1: Normal case
  console.assert(
    lengthOfLongestSubstring("abcabcbb") === 3,
    'Test 1 failed: "abcabcbb"'
  );

  // Test case 2: All same characters
  console.assert(
    lengthOfLongestSubstring("bbbbb") === 1,
    'Test 2 failed: "bbbbb"'
  );

  // Test case 3: Repeating pattern
  console.assert(
    lengthOfLongestSubstring("pwwkew") === 3,
    'Test 3 failed: "pwwkew"'
  );

  // Test case 4: Empty string
  console.assert(lengthOfLongestSubstring("") === 0, 'Test 4 failed: ""');

  // Test case 5: Single space
  console.assert(lengthOfLongestSubstring(" ") === 1, 'Test 5 failed: " "');

  // Test case 6: Non-adjacent duplicate
  console.assert(
    lengthOfLongestSubstring("dvdf") === 3,
    'Test 6 failed: "dvdf"'
  );

  // Test optimized version
  console.assert(
    lengthOfLongestSubstringOptimized("abcabcbb") === 3,
    "Optimized test failed"
  );

  // Test getting actual substring
  console.assert(
    longestSubstringWithoutRepeating("abcabcbb") === "abc",
    "Substring test failed"
  );

  console.log("All test cases passed!");
}

runTests();

export {
  lengthOfLongestSubstring,
  lengthOfLongestSubstringOptimized,
  longestSubstringWithoutRepeating,
};

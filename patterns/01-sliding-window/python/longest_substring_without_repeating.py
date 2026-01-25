# Longest Substring Without Repeating Characters (LeetCode #3)
# Pattern: Sliding Window (Dynamic Size)
# Difficulty: Medium
# Link: https://leetcode.com/problems/longest-substring-without-repeating-characters/

# Problem Statement:
# Given a string s, find the length of the longest substring without repeating characters.

# Example 1:
# Input: s = "abcabcbb"
# Output: 3
# Explanation: The answer is "abc", with the length of 3.


def length_of_longest_substring(s: str) -> int:
    """
    Finds the length of the longest substring without repeating characters.
    Uses a set to track characters in the current window.

    Time Complexity: O(n) - each character is visited at most twice
    Space Complexity: O(min(m, n)) - where m is the character set size

    Args:
        s: Input string

    Returns:
        Length of the longest substring without repeating characters
    """
    if not s:
        return 0

    char_set = set()
    max_length = 0
    left = 0

    for right in range(len(s)):
        # Shrink window while we have a duplicate
        while s[right] in char_set:
            char_set.remove(s[left])
            left += 1

        # Add current character to the window
        char_set.add(s[right])

        # Update maximum length
        max_length = max(max_length, right - left + 1)

    return max_length


def length_of_longest_substring_optimized(s: str) -> int:
    """
    Optimized version using dictionary to jump directly to the right position.
    Instead of shrinking one by one, we jump past the duplicate.

    Time Complexity: O(n) - single pass
    Space Complexity: O(min(m, n)) - where m is the character set size

    Args:
        s: Input string

    Returns:
        Length of the longest substring without repeating characters
    """
    if not s:
        return 0

    # Map character to its last seen index
    char_index = {}
    max_length = 0
    left = 0

    for right, char in enumerate(s):
        # If we've seen this character and it's in our current window
        if char in char_index and char_index[char] >= left:
            # Move left pointer past the previous occurrence
            left = char_index[char] + 1

        # Update the character's position
        char_index[char] = right

        # Update maximum length
        max_length = max(max_length, right - left + 1)

    return max_length


def longest_substring_without_repeating(s: str) -> str:
    """
    Returns the actual longest substring (not just the length).

    Args:
        s: Input string

    Returns:
        The longest substring without repeating characters
    """
    if not s:
        return ""

    char_index = {}
    max_length = 0
    max_start = 0
    left = 0

    for right, char in enumerate(s):
        if char in char_index and char_index[char] >= left:
            left = char_index[char] + 1

        char_index[char] = right

        if right - left + 1 > max_length:
            max_length = right - left + 1
            max_start = left

    return s[max_start : max_start + max_length]


# Visual Walkthrough:
# s = "abcabcbb"
#
# right=0: 'a' -> char_set={a}, window="a", max_length=1
# right=1: 'b' -> char_set={a,b}, window="ab", max_length=2
# right=2: 'c' -> char_set={a,b,c}, window="abc", max_length=3
# right=3: 'a' -> duplicate! shrink until 'a' removed
#          -> char_set={b,c,a}, window="bca", max_length=3
# right=4: 'b' -> duplicate! shrink
#          -> char_set={c,a,b}, window="cab", max_length=3
# ...continues...


# Test Cases
if __name__ == "__main__":
    # Test case 1: Normal case
    assert length_of_longest_substring("abcabcbb") == 3

    # Test case 2: All same characters
    assert length_of_longest_substring("bbbbb") == 1

    # Test case 3: Repeating pattern
    assert length_of_longest_substring("pwwkew") == 3

    # Test case 4: Empty string
    assert length_of_longest_substring("") == 0

    # Test case 5: Single space
    assert length_of_longest_substring(" ") == 1

    # Test case 6: Non-adjacent duplicate
    assert length_of_longest_substring("dvdf") == 3

    # Test optimized version
    assert length_of_longest_substring_optimized("abcabcbb") == 3

    # Test getting actual substring
    assert longest_substring_without_repeating("abcabcbb") == "abc"

    print("All test cases passed!")

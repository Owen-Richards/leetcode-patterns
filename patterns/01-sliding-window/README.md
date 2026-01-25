# Sliding Window Pattern

## Overview

The Sliding Window pattern is used to perform operations on a specific window size of an array or linked list, such as finding the longest subarray, shortest subarray, or calculating a running average.

## Visual Representation

```
Fixed Window (size = 3):
Array: [1, 2, 3, 4, 5, 6, 7]
        ├──────┤              Window 1: [1, 2, 3]
           ├──────┤           Window 2: [2, 3, 4]
              ├──────┤        Window 3: [3, 4, 5]
                 ├──────┤     Window 4: [4, 5, 6]
                    ├──────┤  Window 5: [5, 6, 7]

Dynamic Window:
Array: [1, 2, 3, 4, 5, 6, 7]
        ├─┤                   Small window
        ├────────┤            Window grows
           ├─────┤            Window shrinks and slides
```

## When to Use

- Problems involving contiguous subarrays or substrings
- Finding max/min sum of a subarray of size k
- Longest/shortest substring with certain conditions
- Problems asking for "at most k" or "exactly k" distinct elements

## Pattern Template

### Fixed Window Size

```
Initialize window_sum = sum of first k elements
Initialize max_sum = window_sum

For i from k to n-1:
    Add element at i to window_sum
    Remove element at i-k from window_sum
    Update max_sum if window_sum is larger

Return max_sum
```

### Dynamic Window Size

```
Initialize left = 0
Initialize result

For right from 0 to n-1:
    Add element at right to window

    While window is invalid:
        Remove element at left from window
        Move left forward

    Update result with current window

Return result
```

## Complexity Analysis

| Operation | Time | Space |
|-----------|------|-------|
| Fixed Window | O(n) | O(1) |
| Dynamic Window | O(n) | O(k) where k is unique elements |

## Common Variations

### 1. Fixed Window Size
- Maximum sum subarray of size k
- Average of all subarrays of size k

### 2. Dynamic Window - Find Maximum
- Longest substring without repeating characters
- Longest substring with at most k distinct characters

### 3. Dynamic Window - Find Minimum
- Minimum size subarray sum
- Shortest substring containing all characters

### 4. Window with Counter/HashMap
- Find all anagrams in a string
- Permutation in string

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Maximum Sum Subarray of Size K](./csharp/MaxSumSubarray.cs) | Easy | Fixed window |
| 2 | [Longest Substring Without Repeating](./csharp/LongestSubstringWithoutRepeating.cs) | Medium | Dynamic window + HashSet |
| 3 | [Minimum Window Substring](./csharp/MinimumWindowSubstring.cs) | Hard | Dynamic window + HashMap |
| 4 | [Find All Anagrams](./csharp/FindAllAnagrams.cs) | Medium | Fixed window + HashMap |
| 5 | [Maximum of All Subarrays of Size K](./csharp/MaxOfSubarrays.cs) | Hard | Deque optimization |

## Tips and Tricks

1. **Fixed vs Dynamic**: If window size is given, use fixed; if you need to find optimal size, use dynamic
2. **HashMap for Frequency**: When dealing with character/element counts, use a HashMap
3. **Two Conditions**: Often need to track when to expand (always) and when to shrink (condition met)
4. **Deque for Max/Min**: Use a deque (monotonic queue) when finding max/min in each window

## Common Mistakes

1. Off-by-one errors in window boundaries
2. Forgetting to shrink the window when condition is violated
3. Not handling empty input or window larger than array
4. Using wrong data structure (HashSet vs HashMap)

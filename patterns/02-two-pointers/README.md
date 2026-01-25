# Two Pointers Pattern

## Overview

The Two Pointers pattern uses two pointers to iterate through a data structure, typically moving towards each other or in the same direction. This technique is especially useful for sorted arrays and linked lists.

## Visual Representation

```
Converging Pointers (opposite directions):
Array: [1, 2, 3, 4, 5, 6, 7]
        ^                 ^
       left             right

        [1, 2, 3, 4, 5, 6, 7]
           ^           ^
          left       right

Same Direction Pointers:
Array: [1, 2, 2, 3, 3, 3, 4]
        ^  ^
       slow fast

        [1, 2, 2, 3, 3, 3, 4]
           ^     ^
          slow  fast
```

## When to Use

- Problems with sorted arrays or linked lists
- Finding pairs that satisfy a condition
- Removing duplicates in-place
- Partitioning arrays
- Comparing strings (palindromes)
- Container/area problems

## Pattern Templates

### Converging Pointers (Opposite Ends)

```
Initialize left = 0, right = n - 1

While left < right:
    Calculate current value based on left and right

    If condition is satisfied:
        Record result
        Move one or both pointers
    Else if need larger value:
        Move left forward (left++)
    Else:
        Move right backward (right--)

Return result
```

### Same Direction Pointers

```
Initialize slow = 0

For fast from 0 to n-1:
    If condition at fast is met:
        Process element at fast
        Copy/swap to slow position
        Move slow forward

Return slow (often represents new length)
```

## Complexity Analysis

| Variant | Time | Space |
|---------|------|-------|
| Converging | O(n) | O(1) |
| Same Direction | O(n) | O(1) |

## Common Variations

### 1. Pair Sum (Two Sum II)
- Find pair that sums to target in sorted array
- Converging pointers

### 2. Three Sum / Four Sum
- Extension using one fixed pointer + two pointers
- O(n^2) for 3Sum, O(n^3) for 4Sum

### 3. Remove Duplicates
- Same direction pointers
- Slow pointer marks position, fast scans

### 4. Container With Most Water
- Maximize area, converging pointers
- Move pointer with smaller height

### 5. Trapping Rain Water
- Calculate water at each position
- Track max heights from both sides

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Two Sum II - Sorted Array](./csharp/TwoSumII.cs) | Medium | Converging pointers |
| 2 | [Container With Most Water](./csharp/ContainerWithMostWater.cs) | Medium | Area maximization |
| 3 | [Three Sum](./csharp/ThreeSum.cs) | Medium | Fixed + two pointers |
| 4 | [Remove Duplicates](./csharp/RemoveDuplicates.cs) | Easy | Same direction |

## Tips and Tricks

1. **Sorted Input**: If input isn't sorted and problem needs it, sort first (adds O(n log n))
2. **Skip Duplicates**: In problems like 3Sum, skip duplicate values to avoid duplicate results
3. **Pointer Movement**: Always ask "which pointer should move and why?"
4. **Edge Cases**: Handle arrays with less than 2 elements
5. **In-Place Modification**: Same direction pointers excel at in-place array modification

## Common Mistakes

1. Infinite loops from not moving pointers correctly
2. Off-by-one errors in boundary conditions
3. Forgetting to handle duplicates in combination problems
4. Moving both pointers when only one should move
5. Not considering negative numbers in sum problems

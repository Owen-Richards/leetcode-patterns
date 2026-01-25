# Binary Search Pattern

## Overview

Binary Search is a divide-and-conquer algorithm that efficiently finds a target value in a sorted array by repeatedly dividing the search interval in half. The pattern extends beyond simple search to finding boundaries, rotated arrays, and search space problems.

## Visual Representation

```
Standard Binary Search:
Array: [1, 3, 5, 7, 9, 11, 13, 15, 17]
        ^           ^              ^
       low         mid           high

Target = 7
Step 1: mid=9 > 7, search left half
Step 2: mid=5 < 7, search right half
Step 3: mid=7 == 7, found!

Search Space (non-array):
Finding square root of 16:
Range: [0, 1, 2, 3, 4, 5, 6, 7, 8, ...]
                    ^
                  answer=4
```

## When to Use

- Searching in a sorted array
- Finding boundaries (first/last occurrence)
- Rotated sorted arrays
- Searching in a 2D matrix
- Finding optimal values (min/max that satisfies condition)
- Problems with monotonic condition (true/false boundary)

## Pattern Templates

### Standard Binary Search

```
Initialize low = 0, high = n - 1

While low <= high:
    mid = low + (high - low) / 2    // Avoids overflow

    If array[mid] == target:
        Return mid
    Else if array[mid] < target:
        low = mid + 1
    Else:
        high = mid - 1

Return -1  // Not found
```

### Find First Occurrence (Lower Bound)

```
Initialize low = 0, high = n - 1, result = -1

While low <= high:
    mid = low + (high - low) / 2

    If array[mid] == target:
        result = mid           // Potential answer
        high = mid - 1         // Continue searching left
    Else if array[mid] < target:
        low = mid + 1
    Else:
        high = mid - 1

Return result
```

### Find Last Occurrence (Upper Bound)

```
Initialize low = 0, high = n - 1, result = -1

While low <= high:
    mid = low + (high - low) / 2

    If array[mid] == target:
        result = mid           // Potential answer
        low = mid + 1          // Continue searching right
    Else if array[mid] < target:
        low = mid + 1
    Else:
        high = mid - 1

Return result
```

### Search Space Binary Search

```
Initialize low = minimum_possible, high = maximum_possible

While low < high:
    mid = low + (high - low) / 2

    If condition(mid) is True:
        high = mid             // mid might be answer, search lower
    Else:
        low = mid + 1          // Need higher value

Return low
```

## Complexity Analysis

| Operation | Time | Space |
|-----------|------|-------|
| Standard Search | O(log n) | O(1) |
| First/Last Occurrence | O(log n) | O(1) |
| Search Space | O(log(range) * check_cost) | O(1) |

## Common Variations

### 1. Standard Binary Search
- Find exact target in sorted array

### 2. Boundary Finding
- First/Last occurrence of target
- First element >= target (lower bound)
- Last element <= target (upper bound)

### 3. Rotated Array Search
- Find minimum in rotated array
- Search target in rotated array

### 4. Matrix Search
- Search in row-wise sorted matrix
- Search in row-wise and column-wise sorted matrix

### 5. Search Space Problems
- Find square root
- Koko eating bananas
- Capacity to ship packages

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Binary Search](./csharp/BinarySearch.cs) | Easy | Standard search |
| 2 | [Search in Rotated Array](./csharp/SearchRotatedArray.cs) | Medium | Modified search |
| 3 | [Find Peak Element](./csharp/FindPeakElement.cs) | Medium | Local maximum |
| 4 | [First and Last Position](./csharp/FirstLastPosition.cs) | Medium | Boundary search |

## Tips and Tricks

1. **Overflow Prevention**: Use `mid = low + (high - low) / 2` instead of `(low + high) / 2`
2. **Loop Condition**: Use `low <= high` for standard search, `low < high` for boundary search
3. **Off-by-One**: Be careful with `mid + 1` and `mid - 1` to avoid infinite loops
4. **Monotonic Property**: Binary search works when there's a clear True/False boundary
5. **Search Space**: Think beyond arrays - search over possible answers

## Common Mistakes

1. Integer overflow with `(low + high) / 2`
2. Infinite loops from wrong boundary updates
3. Off-by-one errors at boundaries
4. Not handling empty arrays
5. Confusing `<=` and `<` in loop conditions

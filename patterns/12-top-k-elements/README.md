# Top K Elements Pattern

## Overview

The Top K Elements pattern deals with finding the k largest, smallest, or most frequent elements in a dataset. The primary data structure used is the heap (priority queue), though quickselect is an alternative for some problems.

## Visual Representation

```
Finding Top 3 Elements from [3, 1, 5, 12, 2, 11]

Using Min-Heap of size K=3:
Step 1: Add 3  -> heap: [3]
Step 2: Add 1  -> heap: [1, 3]
Step 3: Add 5  -> heap: [1, 3, 5]
Step 4: Add 12 -> 12 > 1, replace -> heap: [3, 5, 12]
Step 5: Add 2  -> 2 < 3, skip
Step 6: Add 11 -> 11 > 3, replace -> heap: [5, 11, 12]

Result: [5, 11, 12] (the top 3 largest)
```

## When to Use

- Finding K largest/smallest elements
- Finding Kth largest/smallest element
- K most frequent elements
- K closest points/numbers
- Merging K sorted lists

## Pattern Templates

### Top K Largest (Min-Heap of size K)

```
function topKLargest(nums, k):
    min_heap = new MinHeap()

    for num in nums:
        heap.push(num)

        if heap.size() > k:
            heap.pop()  // Remove smallest

    return heap.elements()  // K largest remain
```

### Top K Smallest (Max-Heap of size K)

```
function topKSmallest(nums, k):
    max_heap = new MaxHeap()

    for num in nums:
        heap.push(num)

        if heap.size() > k:
            heap.pop()  // Remove largest

    return heap.elements()  // K smallest remain
```

### Kth Largest Element

```
function kthLargest(nums, k):
    min_heap = new MinHeap()

    for num in nums:
        heap.push(num)

        if heap.size() > k:
            heap.pop()

    return heap.top()  // The kth largest
```

## Complexity Analysis

| Approach | Time | Space |
|----------|------|-------|
| Heap (Top K) | O(n log k) | O(k) |
| Sort | O(n log n) | O(1) to O(n) |
| QuickSelect | O(n) average, O(n^2) worst | O(1) |

## Common Variations

### 1. Kth Largest Element
- Use min-heap of size K

### 2. K Most Frequent Elements
- Count frequencies first
- Use heap with (freq, element) pairs

### 3. K Closest Points
- Use max-heap with distances

### 4. K Pairs with Smallest Sums
- Use min-heap with (sum, indices)

### 5. Merge K Sorted Lists
- Use min-heap with (value, list_index)

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Kth Largest Element](./csharp/KthLargestElement.cs) | Medium | Min-heap of size K |
| 2 | [Top K Frequent Elements](./csharp/TopKFrequent.cs) | Medium | Frequency + heap |
| 3 | [K Closest Points](./csharp/KClosestPoints.cs) | Medium | Distance + max-heap |

## Tips and Tricks

1. **Min-Heap for Largest**: Use min-heap of size K for top K largest
2. **Max-Heap for Smallest**: Use max-heap of size K for top K smallest
3. **Frequency Problems**: First count frequencies, then use heap
4. **QuickSelect**: Consider for Kth element when average O(n) is acceptable
5. **Stability**: Heap doesn't preserve order of equal elements

## Common Mistakes

1. Using wrong heap type (max vs min)
2. Forgetting to limit heap size to K
3. Not handling ties correctly
4. Off-by-one errors with K (0-indexed vs 1-indexed)

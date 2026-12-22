# LeetCode Patterns

Notes on eight common algorithm patterns, with 14 problems solved in **C#**, **Python**, and **TypeScript**.

## Why This Repository?

Most LeetCode problems follow a limited set of patterns. By mastering these patterns, you can approach new problems systematically rather than memorizing solutions.

## Pattern Overview

| Pattern | Key technique | Time | Problems solved |
|---------|---------------|------|----------------:|
| [Sliding Window](./patterns/01-sliding-window/) | Variable or fixed window | O(n) | 2 |
| [Two Pointers](./patterns/02-two-pointers/) | Converging pointers | O(n) | 2 |
| [Tree BFS](./patterns/07-tree-bfs/) | Level-order traversal | O(n) | 1 |
| [Tree DFS](./patterns/08-tree-dfs/) | Depth-first traversal | O(n) | 2 |
| [Binary Search](./patterns/11-binary-search/) | Divide and conquer | O(log n) | 2 |
| [Top K Elements](./patterns/12-top-k-elements/) | Heap | O(n log k) | 1 |
| [Dynamic Programming](./patterns/14-dynamic-programming/) | Optimal substructure | Varies | 2 |
| [Graph Traversal](./patterns/15-graph-traversal/) | BFS and DFS on graphs | O(V+E) | 2 |

## How to Use This Repository

### 1. Study a Pattern
```
patterns/
  01-sliding-window/
    README.md           <- Start here: understand the pattern
    csharp/             <- C# implementations
    python/             <- Python implementations
    typescript/         <- TypeScript implementations
```

### 2. Practice

`problems/` lists further problems to try by difficulty. Most of those are not solved here.

`templates/solution-template.md` is the format used for each write-up.

## Pattern Selection Guide

```
Is it about finding subarrays/substrings?
├── Yes: Sliding Window or Two Pointers
└── No: Continue...

Is the input sorted or can sorting help?
├── Yes: Binary Search, Two Pointers, or Merge Intervals
└── No: Continue...

Does it involve a linked list?
├── Yes: Fast/Slow Pointers or Linked List Reversal
└── No: Continue...

Is it a tree/graph problem?
├── Tree: Tree BFS (level-order) or Tree DFS (path-based)
└── Graph: Graph BFS/DFS

Does it ask for top/smallest/frequent K elements?
├── Yes: Top K Elements or Two Heaps
└── No: Continue...

Does it ask for all combinations/permutations?
├── Yes: Subsets pattern (Backtracking)
└── No: Continue...

Can the problem be broken into subproblems?
├── Yes: Dynamic Programming
└── No: Consider brute force with optimization
```

## Language-Specific Notes

### C#
- Uses `List<T>`, `Dictionary<K,V>`, `HashSet<T>`
- `PriorityQueue<TElement, TPriority>` available in .NET 6+
- LINQ for functional operations

### Python
- Uses `list`, `dict`, `set`
- `heapq` for heap operations (min-heap only, negate for max-heap)
- List comprehensions for concise code

### TypeScript
- Uses `Array`, `Map`, `Set`
- No built-in heap (implementations provided)
- Type safety helps catch errors early

## Contributing

1. Fork the repository
2. Add a new problem using the [solution template](./templates/solution-template.md)
3. Include solutions in all three languages
4. Submit a pull request

## Resources

### Books
- "Cracking the Coding Interview" by Gayle McDowell
- "Elements of Programming Interviews" by Aziz, Lee, Prakash
- "Algorithm Design Manual" by Steven Skiena

### Online Platforms
- [LeetCode](https://leetcode.com) - Primary problem source
- [NeetCode](https://neetcode.io) - Pattern-based roadmap
- [AlgoExpert](https://algoexpert.io) - Video explanations

### Visualizations
- [VisuAlgo](https://visualgo.net) - Algorithm animations
- [Algorithm Visualizer](https://algorithm-visualizer.org)

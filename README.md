# LeetCode Patterns - Master Problem-Solving Techniques

A comprehensive collection of algorithm patterns for coding interviews, with solutions in **C#**, **Python**, and **TypeScript**.

## Why This Repository?

Most LeetCode problems follow a limited set of patterns. By mastering these patterns, you can approach new problems systematically rather than memorizing solutions.

## Pattern Overview

| # | Pattern | Key Technique | Time Complexity | Problems |
|---|---------|---------------|-----------------|----------|
| 01 | [Sliding Window](./patterns/01-sliding-window/) | Variable/Fixed window traversal | O(n) | 5 |
| 02 | [Two Pointers](./patterns/02-two-pointers/) | Converging/Diverging pointers | O(n) | 4 |
| 03 | [Fast & Slow Pointers](./patterns/03-fast-slow-pointers/) | Cycle detection | O(n) | 3 |
| 04 | [Merge Intervals](./patterns/04-merge-intervals/) | Interval manipulation | O(n log n) | 3 |
| 05 | [Cyclic Sort](./patterns/05-cyclic-sort/) | In-place sorting [1,n] | O(n) | 3 |
| 06 | [Linked List Reversal](./patterns/06-linked-list-reversal/) | In-place reversal | O(n) | 3 |
| 07 | [Tree BFS](./patterns/07-tree-bfs/) | Level-order traversal | O(n) | 3 |
| 08 | [Tree DFS](./patterns/08-tree-dfs/) | Depth-first traversal | O(n) | 4 |
| 09 | [Two Heaps](./patterns/09-two-heaps/) | Min/Max heap combination | O(log n) | 3 |
| 10 | [Subsets](./patterns/10-subsets/) | Backtracking/BFS | O(2^n) | 3 |
| 11 | [Binary Search](./patterns/11-binary-search/) | Divide and conquer | O(log n) | 4 |
| 12 | [Top K Elements](./patterns/12-top-k-elements/) | Heap/QuickSelect | O(n log k) | 3 |
| 13 | [K-Way Merge](./patterns/13-k-way-merge/) | Merge sorted arrays | O(n log k) | 3 |
| 14 | [Dynamic Programming](./patterns/14-dynamic-programming/) | Optimal substructure | Varies | 5 |
| 15 | [Graph Traversal](./patterns/15-graph-traversal/) | BFS/DFS on graphs | O(V+E) | 4 |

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

### 2. Practice Problems by Difficulty
```
problems/
  easy/       <- Start here if new to the pattern
  medium/     <- Core interview problems
  hard/       <- Challenge yourself
```

### 3. Use the Solution Template
```
templates/
  solution-template.md  <- Use this format for your own solutions
```

## Study Plans

### Beginner (2 weeks)
| Week | Focus | Patterns |
|------|-------|----------|
| 1 | Arrays & Strings | Sliding Window, Two Pointers, Binary Search |
| 2 | Linked Lists & Trees | Fast/Slow Pointers, Tree BFS, Tree DFS |

### Intermediate (4 weeks)
| Week | Focus | Patterns |
|------|-------|----------|
| 1 | Arrays | Sliding Window, Two Pointers, Cyclic Sort |
| 2 | Linked Lists | Fast/Slow Pointers, Linked List Reversal, Merge Intervals |
| 3 | Trees & Heaps | Tree BFS, Tree DFS, Two Heaps, Top K Elements |
| 4 | Advanced | Binary Search, K-Way Merge, Subsets |

### Advanced (6 weeks)
| Week | Focus | Patterns |
|------|-------|----------|
| 1-2 | Core Patterns | All basic patterns |
| 3-4 | Dynamic Programming | 1D DP, 2D DP, State Machine |
| 5-6 | Graphs | BFS, DFS, Topological Sort, Union Find |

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

## License

MIT License - Feel free to use for learning and interview preparation!

---

**Happy Coding!** Remember: Understanding patterns > memorizing solutions.

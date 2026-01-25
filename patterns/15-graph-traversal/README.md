# Graph Traversal Pattern

## Overview

Graph traversal involves visiting all nodes in a graph systematically. The two main approaches are Breadth-First Search (BFS) for level-by-level exploration and Depth-First Search (DFS) for path-based exploration.

## Visual Representation

```
Graph:
    0 --- 1
    |     |
    |     |
    2 --- 3 --- 4

Adjacency List:
0: [1, 2]
1: [0, 3]
2: [0, 3]
3: [1, 2, 4]
4: [3]

BFS from 0: 0 -> 1, 2 -> 3 -> 4
(level by level)

DFS from 0: 0 -> 1 -> 3 -> 2 -> 4 (or other valid orderings)
(go deep first)
```

## When to Use

### Use BFS When:
- Finding shortest path (unweighted)
- Level-order traversal needed
- Finding connected components
- Detecting cycles at earliest point

### Use DFS When:
- Exploring all paths
- Detecting cycles
- Topological sorting
- Finding connected components
- Backtracking problems

## Pattern Templates

### BFS Template

```
function bfs(graph, start):
    queue = [start]
    visited = {start}

    while queue is not empty:
        node = queue.dequeue()

        process(node)

        for neighbor in graph[node]:
            if neighbor not in visited:
                visited.add(neighbor)
                queue.enqueue(neighbor)
```

### DFS Template (Iterative)

```
function dfs(graph, start):
    stack = [start]
    visited = set()

    while stack is not empty:
        node = stack.pop()

        if node in visited:
            continue
        visited.add(node)

        process(node)

        for neighbor in graph[node]:
            if neighbor not in visited:
                stack.push(neighbor)
```

### DFS Template (Recursive)

```
function dfs(graph, node, visited):
    if node in visited:
        return
    visited.add(node)

    process(node)

    for neighbor in graph[node]:
        dfs(graph, neighbor, visited)
```

### Grid BFS/DFS

```
directions = [(0,1), (0,-1), (1,0), (-1,0)]

function bfs_grid(grid, start_row, start_col):
    queue = [(start_row, start_col)]
    visited = set()
    visited.add((start_row, start_col))

    while queue:
        row, col = queue.dequeue()

        for dr, dc in directions:
            new_row, new_col = row + dr, col + dc

            if is_valid(new_row, new_col) and (new_row, new_col) not in visited:
                visited.add((new_row, new_col))
                queue.enqueue((new_row, new_col))
```

## Complexity Analysis

| Algorithm | Time | Space |
|-----------|------|-------|
| BFS | O(V + E) | O(V) |
| DFS | O(V + E) | O(V) |
| Grid BFS/DFS | O(rows * cols) | O(rows * cols) |

Where V = vertices, E = edges

## Common Variations

### 1. Connected Components
- Count islands, find regions
- Union-Find alternative

### 2. Shortest Path
- BFS for unweighted graphs
- Dijkstra for weighted graphs

### 3. Cycle Detection
- DFS with color marking
- Track recursion stack

### 4. Topological Sort
- DFS with post-order collection
- Kahn's algorithm (BFS)

### 5. Bipartite Check
- BFS/DFS with 2-coloring

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Number of Islands](./csharp/NumberOfIslands.cs) | Medium | Grid DFS/BFS |
| 2 | [Course Schedule](./csharp/CourseSchedule.cs) | Medium | Topological sort |
| 3 | [Clone Graph](./csharp/CloneGraph.cs) | Medium | BFS/DFS with mapping |
| 4 | [Pacific Atlantic Water Flow](./csharp/PacificAtlantic.cs) | Medium | Multi-source BFS |

## Tips and Tricks

1. **Choose BFS for Shortest Path**: BFS guarantees shortest path in unweighted graphs
2. **Use Visited Set**: Always track visited nodes to avoid infinite loops
3. **Grid Problems**: Use direction arrays for cleaner code
4. **Mark as Visited Early**: In BFS, mark visited when adding to queue, not when processing
5. **Topological Sort**: Use DFS post-order or Kahn's BFS algorithm

## Common Mistakes

1. Not marking nodes as visited (infinite loops)
2. Marking visited too late (processing duplicates)
3. Wrong boundary checks in grid problems
4. Not handling disconnected components
5. Confusing directed and undirected graphs

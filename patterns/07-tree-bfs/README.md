# Tree BFS (Breadth-First Search) Pattern

## Overview

Tree BFS explores a tree level by level, using a queue to process nodes in order of their distance from the root. It's ideal for problems involving level-order traversal or finding the shortest path to a target.

## Visual Representation

```
Tree Structure:
        1
       / \
      2   3
     / \   \
    4   5   6

BFS Traversal (Level Order):
Level 0: [1]
Level 1: [2, 3]
Level 2: [4, 5, 6]

Output: [[1], [2, 3], [4, 5, 6]]
```

## When to Use

- Level-order traversal
- Finding minimum depth
- Connecting nodes at same level
- Zigzag traversal
- Right/left side view of tree
- Cousins in binary tree

## Pattern Template

### Basic Level Order Traversal

```
function bfs(root):
    if root is null:
        return []

    result = []
    queue = [root]

    while queue is not empty:
        level_size = queue.size()
        current_level = []

        for i from 0 to level_size - 1:
            node = queue.dequeue()
            current_level.append(node.val)

            if node.left:
                queue.enqueue(node.left)
            if node.right:
                queue.enqueue(node.right)

        result.append(current_level)

    return result
```

## Complexity Analysis

| Operation | Time | Space |
|-----------|------|-------|
| Level Order | O(n) | O(w) where w is max width |
| Find Depth | O(n) | O(w) |

Maximum width w is at most n/2 for a complete binary tree.

## Common Variations

### 1. Level Order Traversal
- Process all nodes level by level

### 2. Zigzag Level Order
- Alternate direction each level

### 3. Right Side View
- Last node of each level

### 4. Connect Level Nodes
- Link nodes at same level

### 5. Maximum/Minimum Depth
- Count levels to deepest/shallowest leaf

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Level Order Traversal](./csharp/LevelOrderTraversal.cs) | Medium | Basic BFS |
| 2 | [Zigzag Level Order](./csharp/ZigzagLevelOrder.cs) | Medium | Direction toggle |
| 3 | [Binary Tree Right Side View](./csharp/RightSideView.cs) | Medium | Last of each level |

## Tips and Tricks

1. **Track Level Size**: Save queue size before processing each level
2. **Null Checks**: Always check for null before adding to queue
3. **Direction Toggle**: Use a boolean flag for zigzag patterns
4. **Last Node**: Track position in level for right/left side view

## Common Mistakes

1. Not tracking level boundaries correctly
2. Forgetting to check for null root
3. Adding null children to queue
4. Confusing level size with total queue size

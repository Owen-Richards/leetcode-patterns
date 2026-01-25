# Tree DFS (Depth-First Search) Pattern

## Overview

Tree DFS explores a tree by going as deep as possible along each branch before backtracking. It's ideal for problems involving paths, path sums, or tree structure validation.

## Visual Representation

```
Tree Structure:
        1
       / \
      2   3
     / \   \
    4   5   6

DFS Traversals:
- Preorder  (Root-Left-Right): 1, 2, 4, 5, 3, 6
- Inorder   (Left-Root-Right): 4, 2, 5, 1, 3, 6
- Postorder (Left-Right-Root): 4, 5, 2, 6, 3, 1

DFS Path Search (finding path to 5):
    1           1           1
   / \    ->   /       ->  /
  2   3       2           2
 / \         / \           \
4   5       4   5           5  <- Found!
```

## When to Use

- Path-related problems (find path, path sum)
- Tree structure validation (BST, symmetric, balanced)
- Tree modification (invert, flatten)
- Subtree problems
- Finding ancestors or descendants

## Pattern Templates

### Recursive DFS (Most Common)

```
function dfs(node):
    if node is null:
        return base_case

    // Process current node (preorder)

    left_result = dfs(node.left)
    right_result = dfs(node.right)

    // Process current node (postorder)

    return combined_result
```

### Iterative DFS with Stack

```
function dfs(root):
    if root is null:
        return result

    stack = [root]

    while stack is not empty:
        node = stack.pop()

        // Process node

        if node.right:
            stack.push(node.right)
        if node.left:
            stack.push(node.left)

    return result
```

### DFS with Path Tracking

```
function dfs(node, path, result):
    if node is null:
        return

    path.append(node.val)

    if node is leaf:
        result.append(copy(path))
    else:
        dfs(node.left, path, result)
        dfs(node.right, path, result)

    path.pop()  // Backtrack
```

## Complexity Analysis

| Operation | Time | Space |
|-----------|------|-------|
| Visit all nodes | O(n) | O(h) recursive stack |
| Find path | O(n) | O(h) |
| Path tracking | O(n) | O(n * h) for all paths |

Where h = height of tree (log n for balanced, n for skewed)

## Common Variations

### 1. Preorder Traversal
- Process node, then children
- Used for: copying tree, serialization

### 2. Inorder Traversal
- Process left, node, then right
- Used for: BST problems (gives sorted order)

### 3. Postorder Traversal
- Process children, then node
- Used for: deleting tree, calculating heights

### 4. Path Problems
- Find path to target
- All paths from root to leaves
- Path sum problems

### 5. Tree Validation
- Validate BST
- Check if balanced
- Check if symmetric

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Path Sum](./csharp/PathSum.cs) | Easy | Path tracking |
| 2 | [Validate BST](./csharp/ValidateBST.cs) | Medium | Range validation |
| 3 | [Binary Tree Paths](./csharp/BinaryTreePaths.cs) | Easy | Path collection |
| 4 | [Maximum Depth](./csharp/MaximumDepth.cs) | Easy | Postorder |

## Tips and Tricks

1. **Return Early**: Use base cases to handle null nodes
2. **Postorder for Heights**: Calculate subtree properties bottom-up
3. **Preorder for Copying**: Create nodes as you traverse
4. **Inorder for BST**: Elements come out sorted
5. **Track State**: Pass additional parameters for path/sum tracking

## Common Mistakes

1. Not handling null nodes properly
2. Forgetting to backtrack when tracking paths
3. Modifying tree while traversing (causes issues)
4. Off-by-one errors in depth calculations
5. Not considering single-node trees

# Dynamic Programming Pattern

## Overview

Dynamic Programming (DP) is an algorithmic technique for solving optimization problems by breaking them down into simpler subproblems and storing the results to avoid redundant calculations. It applies when a problem has overlapping subproblems and optimal substructure.

## Visual Representation

```
Fibonacci Example (Overlapping Subproblems):

                    fib(5)
                   /      \
               fib(4)    fib(3)
              /    \     /    \
          fib(3) fib(2) fib(2) fib(1)
          /   \
      fib(2) fib(1)

Without memoization: O(2^n) - many repeated calculations
With memoization: O(n) - each subproblem solved once

DP Table (Bottom-Up):
Index:  0  1  2  3  4  5
Value:  0  1  1  2  3  5
```

## When to Use

- Counting problems (number of ways)
- Optimization problems (min/max)
- Problems asking for possibility (can we achieve X?)
- Problems with choices at each step
- Problems with overlapping subproblems
- Problems with optimal substructure

## Pattern Templates

### Top-Down (Memoization)

```
memo = {}

function dp(state):
    if state in memo:
        return memo[state]

    if base_case:
        return base_value

    result = recurrence_relation(dp(smaller_states))
    memo[state] = result
    return result
```

### Bottom-Up (Tabulation)

```
Initialize dp array with base cases

for state in states (ordered by dependencies):
    dp[state] = recurrence_relation(dp[smaller_states])

return dp[final_state]
```

### Space-Optimized

```
// When dp[i] only depends on dp[i-1] and dp[i-2]
prev2 = base_case_0
prev1 = base_case_1

for i in range(2, n+1):
    current = recurrence(prev1, prev2)
    prev2 = prev1
    prev1 = current

return prev1
```

## Complexity Analysis

| Approach | Time | Space |
|----------|------|-------|
| Top-Down | O(states * transition) | O(states) |
| Bottom-Up | O(states * transition) | O(states) |
| Space-Optimized | O(states * transition) | O(1) or O(n) |

## Common DP Categories

### 1. Linear DP
- Climbing Stairs, House Robber
- State depends on previous 1-2 elements

### 2. Grid DP
- Unique Paths, Minimum Path Sum
- 2D state space

### 3. String DP
- Longest Common Subsequence, Edit Distance
- Two strings comparison

### 4. Interval DP
- Matrix Chain Multiplication, Burst Balloons
- Process intervals/subarrays

### 5. State Machine DP
- Best Time to Buy and Sell Stock
- Multiple states to track

### 6. Knapsack DP
- 0/1 Knapsack, Coin Change
- Selection with constraints

## Problems in This Section

| # | Problem | Difficulty | Key Concept |
|---|---------|------------|-------------|
| 1 | [Climbing Stairs](./csharp/ClimbingStairs.cs) | Easy | Linear DP |
| 2 | [House Robber](./csharp/HouseRobber.cs) | Medium | Linear DP with skip |
| 3 | [Longest Common Subsequence](./csharp/LCS.cs) | Medium | String DP |
| 4 | [Coin Change](./csharp/CoinChange.cs) | Medium | Unbounded Knapsack |
| 5 | [Unique Paths](./csharp/UniquePaths.cs) | Medium | Grid DP |

## DP Problem-Solving Framework

### Step 1: Identify if DP applies
- Can the problem be broken into subproblems?
- Do subproblems overlap?
- Does optimal solution contain optimal sub-solutions?

### Step 2: Define State
- What information do we need to solve a subproblem?
- Example: dp[i] = max profit using first i houses

### Step 3: Find Recurrence Relation
- How does dp[i] relate to smaller states?
- Example: dp[i] = max(dp[i-1], dp[i-2] + nums[i])

### Step 4: Identify Base Cases
- What are the smallest subproblems?
- Example: dp[0] = nums[0], dp[1] = max(nums[0], nums[1])

### Step 5: Determine Computation Order
- Which states depend on which?
- Compute dependencies before dependents

### Step 6: Optimize Space (if possible)
- Can we reduce space by only keeping necessary states?

## Tips and Tricks

1. **Start with Recursion**: Write recursive solution first, then optimize
2. **Draw State Diagram**: Visualize how states relate
3. **1D before 2D**: Try simpler state representation first
4. **Base Cases Matter**: Most bugs come from incorrect base cases
5. **Think Backwards**: Sometimes easier to think from end to start

## Common Mistakes

1. Incorrect base case initialization
2. Wrong loop boundaries (off-by-one)
3. Accessing out-of-bounds indices
4. Forgetting to handle edge cases (empty input)
5. Not considering all state transitions

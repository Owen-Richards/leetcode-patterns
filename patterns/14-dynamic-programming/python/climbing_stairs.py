# Climbing Stairs (LeetCode #70)
# Pattern: Dynamic Programming (Linear)
# Difficulty: Easy
# Link: https://leetcode.com/problems/climbing-stairs/

# Problem Statement:
# You are climbing a staircase. It takes n steps to reach the top.
# Each time you can either climb 1 or 2 steps.
# In how many distinct ways can you climb to the top?

from typing import Dict
from functools import lru_cache


def climb_stairs(n: int) -> int:
    """
    Bottom-up DP approach with O(n) space.
    dp[i] = number of ways to reach step i

    Time Complexity: O(n)
    Space Complexity: O(n)

    Args:
        n: Number of steps

    Returns:
        Number of distinct ways to climb to the top
    """
    if n <= 2:
        return n

    dp = [0] * (n + 1)
    dp[1] = 1  # One way to reach step 1
    dp[2] = 2  # Two ways to reach step 2 (1+1 or 2)

    for i in range(3, n + 1):
        # To reach step i, we can come from step i-1 or step i-2
        dp[i] = dp[i - 1] + dp[i - 2]

    return dp[n]


def climb_stairs_optimized(n: int) -> int:
    """
    Space-optimized approach using only two variables.
    Since dp[i] only depends on dp[i-1] and dp[i-2].

    Time Complexity: O(n)
    Space Complexity: O(1)

    Args:
        n: Number of steps

    Returns:
        Number of distinct ways to climb to the top
    """
    if n <= 2:
        return n

    prev2, prev1 = 1, 2  # Ways to reach step i-2 and i-1

    for _ in range(3, n + 1):
        current = prev1 + prev2
        prev2 = prev1
        prev1 = current

    return prev1


def climb_stairs_memo(n: int) -> int:
    """
    Top-down (memoization) approach.
    Recursive solution with caching.

    Time Complexity: O(n)
    Space Complexity: O(n) for memo + O(n) for recursion stack

    Args:
        n: Number of steps

    Returns:
        Number of distinct ways to climb to the top
    """
    memo: Dict[int, int] = {}

    def helper(steps: int) -> int:
        if steps <= 2:
            return steps

        if steps in memo:
            return memo[steps]

        result = helper(steps - 1) + helper(steps - 2)
        memo[steps] = result
        return result

    return helper(n)


@lru_cache(maxsize=None)
def climb_stairs_lru(n: int) -> int:
    """
    Using Python's built-in memoization decorator.

    Args:
        n: Number of steps

    Returns:
        Number of distinct ways to climb to the top
    """
    if n <= 2:
        return n
    return climb_stairs_lru(n - 1) + climb_stairs_lru(n - 2)


def climb_stairs_k_steps(n: int, k: int) -> int:
    """
    Generalized version: climb 1 to k steps at a time.

    Args:
        n: Number of steps
        k: Maximum steps allowed at a time

    Returns:
        Number of distinct ways to climb to the top
    """
    dp = [0] * (n + 1)
    dp[0] = 1  # One way to stay at step 0

    for i in range(1, n + 1):
        for j in range(1, min(k, i) + 1):
            dp[i] += dp[i - j]

    return dp[n]


# Visual Walkthrough:
# n = 5
#
# State definition: dp[i] = number of ways to reach step i
# Recurrence: dp[i] = dp[i-1] + dp[i-2]
#
# dp[1] = 1
# dp[2] = 2
# dp[3] = dp[2] + dp[1] = 3
# dp[4] = dp[3] + dp[2] = 5
# dp[5] = dp[4] + dp[3] = 8


# Test Cases
if __name__ == "__main__":
    # Test case 1
    assert climb_stairs(1) == 1

    # Test case 2
    assert climb_stairs(2) == 2

    # Test case 3
    assert climb_stairs(3) == 3

    # Test case 4
    assert climb_stairs(5) == 8

    # Test case 5
    assert climb_stairs(10) == 89

    # Test optimized version
    assert climb_stairs_optimized(5) == 8

    # Test memoization version
    assert climb_stairs_memo(5) == 8

    # Test LRU cache version
    assert climb_stairs_lru(5) == 8

    # Test generalized k steps (k=2 should match original)
    assert climb_stairs_k_steps(5, 2) == 8

    # Test k=3 (more options)
    assert climb_stairs_k_steps(4, 3) == 7  # 1111, 112, 121, 211, 13, 31, 22

    print("All test cases passed!")

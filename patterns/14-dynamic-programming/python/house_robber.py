# House Robber (LeetCode #198)
# Pattern: Dynamic Programming (Linear)
# Difficulty: Medium
# Link: https://leetcode.com/problems/house-robber/

# Problem Statement:
# Rob houses along a street without robbing adjacent houses.
# Return the maximum amount of money you can rob.

from typing import List


def rob(nums: List[int]) -> int:
    """
    Bottom-up DP approach with O(n) space.
    dp[i] = maximum money that can be robbed from houses 0 to i

    Time Complexity: O(n)
    Space Complexity: O(n)

    Args:
        nums: Amount of money in each house

    Returns:
        Maximum amount that can be robbed
    """
    if not nums:
        return 0

    if len(nums) == 1:
        return nums[0]

    n = len(nums)
    dp = [0] * n

    dp[0] = nums[0]
    dp[1] = max(nums[0], nums[1])

    for i in range(2, n):
        # Either skip this house (dp[i-1]) or rob it (dp[i-2] + nums[i])
        dp[i] = max(dp[i - 1], dp[i - 2] + nums[i])

    return dp[n - 1]


def rob_optimized(nums: List[int]) -> int:
    """
    Space-optimized approach using only two variables.

    Time Complexity: O(n)
    Space Complexity: O(1)

    Args:
        nums: Amount of money in each house

    Returns:
        Maximum amount that can be robbed
    """
    if not nums:
        return 0

    prev2 = 0  # Max money if we're 2 houses back
    prev1 = 0  # Max money if we're 1 house back

    for money in nums:
        # Current max: either skip this house (prev1) or rob it (prev2 + money)
        current = max(prev1, prev2 + money)
        prev2 = prev1
        prev1 = current

    return prev1


def rob_memo(nums: List[int]) -> int:
    """
    Top-down (memoization) approach.

    Time Complexity: O(n)
    Space Complexity: O(n)

    Args:
        nums: Amount of money in each house

    Returns:
        Maximum amount that can be robbed
    """
    if not nums:
        return 0

    memo = {}

    def helper(i: int) -> int:
        if i < 0:
            return 0

        if i in memo:
            return memo[i]

        # Either rob this house or skip it
        result = max(helper(i - 2) + nums[i], helper(i - 1))

        memo[i] = result
        return result

    return helper(len(nums) - 1)


def rob_circular(nums: List[int]) -> int:
    """
    House Robber II (LeetCode #213) - Houses in a circle.
    The first and last house are adjacent.

    Solution: Rob either houses[0..n-2] or houses[1..n-1]

    Args:
        nums: Amount of money in each house (circular)

    Returns:
        Maximum amount that can be robbed
    """
    if not nums:
        return 0

    if len(nums) == 1:
        return nums[0]

    def rob_range(start: int, end: int) -> int:
        prev2, prev1 = 0, 0

        for i in range(start, end + 1):
            current = max(prev1, prev2 + nums[i])
            prev2 = prev1
            prev1 = current

        return prev1

    # Rob houses 0 to n-2 (excluding last)
    # OR rob houses 1 to n-1 (excluding first)
    return max(rob_range(0, len(nums) - 2), rob_range(1, len(nums) - 1))


# Visual Walkthrough:
# nums = [2, 7, 9, 3, 1]
#
# dp[0] = 2
# dp[1] = max(2, 7) = 7
# dp[2] = max(7, 2+9) = 11
# dp[3] = max(11, 7+3) = 11
# dp[4] = max(11, 11+1) = 12
#
# Answer: 12 (rob houses 0, 2, 4)


# Test Cases
if __name__ == "__main__":
    # Test case 1
    assert rob([1, 2, 3, 1]) == 4

    # Test case 2
    assert rob([2, 7, 9, 3, 1]) == 12

    # Test case 3
    assert rob([2, 1, 1, 2]) == 4

    # Test case 4: Single house
    assert rob([1]) == 1

    # Test case 5: Empty
    assert rob([]) == 0

    # Test optimized version
    assert rob_optimized([2, 7, 9, 3, 1]) == 12

    # Test memoization version
    assert rob_memo([2, 7, 9, 3, 1]) == 12

    # Test circular version (House Robber II)
    assert rob_circular([2, 3, 2]) == 3  # Can't rob house 0 and 2 (adjacent in circle)
    assert rob_circular([1, 2, 3, 1]) == 4

    print("All test cases passed!")

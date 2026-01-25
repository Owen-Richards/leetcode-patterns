# Course Schedule (LeetCode #207)
# Pattern: Graph Traversal (Topological Sort / Cycle Detection)
# Difficulty: Medium
# Link: https://leetcode.com/problems/course-schedule/

# Problem Statement:
# Determine if you can finish all courses given prerequisites.
# Return false if there's a circular dependency.

from typing import List
from collections import deque, defaultdict


def can_finish_dfs(num_courses: int, prerequisites: List[List[int]]) -> bool:
    """
    DFS approach with cycle detection using colors.
    Colors: 0 = unvisited, 1 = visiting (in current path), 2 = visited

    Time Complexity: O(V + E)
    Space Complexity: O(V + E)

    Args:
        num_courses: Number of courses
        prerequisites: List of [course, prerequisite] pairs

    Returns:
        True if all courses can be finished
    """
    # Build adjacency list
    graph = defaultdict(list)
    for course, prereq in prerequisites:
        graph[prereq].append(course)

    # 0 = unvisited, 1 = visiting, 2 = visited
    state = [0] * num_courses

    def has_cycle(course: int) -> bool:
        if state[course] == 1:  # Currently visiting - cycle detected
            return True
        if state[course] == 2:  # Already visited and no cycle
            return False

        # Mark as visiting
        state[course] = 1

        # Check all dependent courses
        for next_course in graph[course]:
            if has_cycle(next_course):
                return True

        # Mark as visited
        state[course] = 2
        return False

    # Check each course for cycles
    for course in range(num_courses):
        if has_cycle(course):
            return False

    return True


def can_finish_bfs(num_courses: int, prerequisites: List[List[int]]) -> bool:
    """
    BFS approach using Kahn's Algorithm (topological sort).
    Process nodes with in-degree 0, reduce in-degrees of neighbors.

    Time Complexity: O(V + E)
    Space Complexity: O(V + E)

    Args:
        num_courses: Number of courses
        prerequisites: List of [course, prerequisite] pairs

    Returns:
        True if all courses can be finished
    """
    # Build adjacency list and in-degree array
    graph = defaultdict(list)
    in_degree = [0] * num_courses

    for course, prereq in prerequisites:
        graph[prereq].append(course)
        in_degree[course] += 1

    # Start with courses that have no prerequisites
    queue = deque([i for i in range(num_courses) if in_degree[i] == 0])

    processed_count = 0

    while queue:
        course = queue.popleft()
        processed_count += 1

        # Reduce in-degree of dependent courses
        for next_course in graph[course]:
            in_degree[next_course] -= 1

            if in_degree[next_course] == 0:
                queue.append(next_course)

    # If we processed all courses, there's no cycle
    return processed_count == num_courses


def find_order(num_courses: int, prerequisites: List[List[int]]) -> List[int]:
    """
    Course Schedule II (LeetCode #210) - Return the ordering of courses.

    Args:
        num_courses: Number of courses
        prerequisites: List of [course, prerequisite] pairs

    Returns:
        Valid course order, or empty list if impossible
    """
    graph = defaultdict(list)
    in_degree = [0] * num_courses

    for course, prereq in prerequisites:
        graph[prereq].append(course)
        in_degree[course] += 1

    queue = deque([i for i in range(num_courses) if in_degree[i] == 0])
    result = []

    while queue:
        course = queue.popleft()
        result.append(course)

        for next_course in graph[course]:
            in_degree[next_course] -= 1

            if in_degree[next_course] == 0:
                queue.append(next_course)

    return result if len(result) == num_courses else []


# Visual Walkthrough:
# num_courses = 4, prerequisites = [[1,0],[2,0],[3,1],[3,2]]
#
# Graph: 0 -> [1, 2], 1 -> [3], 2 -> [3]
# In-degree: [0, 1, 1, 2]
#
# Process: 0 -> 1 -> 2 -> 3 (or 0 -> 2 -> 1 -> 3)
# All 4 courses processed, so possible!


# Test Cases
if __name__ == "__main__":
    # Test case 1: Simple dependency
    assert can_finish_dfs(2, [[1, 0]]) == True

    # Test case 2: Cycle
    assert can_finish_dfs(2, [[1, 0], [0, 1]]) == False

    # Test case 3: Multiple dependencies
    assert can_finish_dfs(4, [[1, 0], [2, 0], [3, 1], [3, 2]]) == True

    # Test BFS version
    assert can_finish_bfs(2, [[1, 0]]) == True
    assert can_finish_bfs(2, [[1, 0], [0, 1]]) == False

    # Test find_order (Course Schedule II)
    order = find_order(4, [[1, 0], [2, 0], [3, 1], [3, 2]])
    assert len(order) == 4
    assert order.index(0) < order.index(1)  # 0 before 1
    assert order.index(0) < order.index(2)  # 0 before 2
    assert order.index(1) < order.index(3)  # 1 before 3
    assert order.index(2) < order.index(3)  # 2 before 3

    # Test find_order with cycle
    assert find_order(2, [[1, 0], [0, 1]]) == []

    print("All test cases passed!")

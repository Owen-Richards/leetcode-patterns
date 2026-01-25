// Course Schedule (LeetCode #207)
// Pattern: Graph Traversal (Topological Sort / Cycle Detection)
// Difficulty: Medium
// Link: https://leetcode.com/problems/course-schedule/

// Problem Statement:
// There are a total of numCourses courses you have to take, labeled from 0 to numCourses - 1.
// You are given an array prerequisites where prerequisites[i] = [ai, bi] indicates
// that you must take course bi first if you want to take course ai.
// Return true if you can finish all courses. Otherwise, return false.

// Example 1:
// Input: numCourses = 2, prerequisites = [[1,0]]
// Output: true
// Explanation: Take course 0 first, then course 1.

// Example 2:
// Input: numCourses = 2, prerequisites = [[1,0],[0,1]]
// Output: false
// Explanation: Circular dependency - impossible to finish.

using System;
using System.Collections.Generic;

public class Solution
{
    /// <summary>
    /// DFS approach with cycle detection using colors.
    /// Colors: 0 = unvisited, 1 = visiting (in current path), 2 = visited
    ///
    /// Time Complexity: O(V + E)
    /// Space Complexity: O(V + E)
    /// </summary>
    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        // Build adjacency list
        var graph = new List<List<int>>();
        for (int i = 0; i < numCourses; i++)
        {
            graph.Add(new List<int>());
        }

        foreach (var prereq in prerequisites)
        {
            int course = prereq[0];
            int prerequisite = prereq[1];
            graph[prerequisite].Add(course);  // prerequisite -> course
        }

        // 0 = unvisited, 1 = visiting, 2 = visited
        int[] state = new int[numCourses];

        // Check each course for cycles
        for (int course = 0; course < numCourses; course++)
        {
            if (HasCycle(graph, course, state))
            {
                return false;
            }
        }

        return true;
    }

    private bool HasCycle(List<List<int>> graph, int course, int[] state)
    {
        if (state[course] == 1)  // Currently visiting - cycle detected
            return true;

        if (state[course] == 2)  // Already visited and no cycle
            return false;

        // Mark as visiting
        state[course] = 1;

        // Check all dependent courses
        foreach (int nextCourse in graph[course])
        {
            if (HasCycle(graph, nextCourse, state))
            {
                return true;
            }
        }

        // Mark as visited
        state[course] = 2;
        return false;
    }

    /// <summary>
    /// BFS approach using Kahn's Algorithm (topological sort).
    /// Process nodes with in-degree 0, reduce in-degrees of neighbors.
    ///
    /// Time Complexity: O(V + E)
    /// Space Complexity: O(V + E)
    /// </summary>
    public bool CanFinishBFS(int numCourses, int[][] prerequisites)
    {
        // Build adjacency list and in-degree array
        var graph = new List<List<int>>();
        int[] inDegree = new int[numCourses];

        for (int i = 0; i < numCourses; i++)
        {
            graph.Add(new List<int>());
        }

        foreach (var prereq in prerequisites)
        {
            int course = prereq[0];
            int prerequisite = prereq[1];
            graph[prerequisite].Add(course);
            inDegree[course]++;
        }

        // Start with courses that have no prerequisites
        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (inDegree[i] == 0)
            {
                queue.Enqueue(i);
            }
        }

        int processedCount = 0;

        while (queue.Count > 0)
        {
            int course = queue.Dequeue();
            processedCount++;

            // Reduce in-degree of dependent courses
            foreach (int nextCourse in graph[course])
            {
                inDegree[nextCourse]--;

                if (inDegree[nextCourse] == 0)
                {
                    queue.Enqueue(nextCourse);
                }
            }
        }

        // If we processed all courses, there's no cycle
        return processedCount == numCourses;
    }

    /// <summary>
    /// Course Schedule II (LeetCode #210) - Return the ordering of courses.
    /// </summary>
    public int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        var graph = new List<List<int>>();
        int[] inDegree = new int[numCourses];

        for (int i = 0; i < numCourses; i++)
        {
            graph.Add(new List<int>());
        }

        foreach (var prereq in prerequisites)
        {
            int course = prereq[0];
            int prerequisite = prereq[1];
            graph[prerequisite].Add(course);
            inDegree[course]++;
        }

        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (inDegree[i] == 0)
            {
                queue.Enqueue(i);
            }
        }

        var result = new List<int>();

        while (queue.Count > 0)
        {
            int course = queue.Dequeue();
            result.Add(course);

            foreach (int nextCourse in graph[course])
            {
                inDegree[nextCourse]--;

                if (inDegree[nextCourse] == 0)
                {
                    queue.Enqueue(nextCourse);
                }
            }
        }

        return result.Count == numCourses ? result.ToArray() : new int[0];
    }
}

// Visual Walkthrough (BFS - Kahn's Algorithm):
// numCourses = 4, prerequisites = [[1,0],[2,0],[3,1],[3,2]]
//
// Graph (prerequisite -> course):
// 0 -> [1, 2]
// 1 -> [3]
// 2 -> [3]
// 3 -> []
//
// In-degree: [0, 1, 1, 2]
//            Course 0 has no prereqs, 3 has 2 prereqs
//
// Step 1: Queue = [0] (only course with in-degree 0)
//         Process 0, reduce in-degree of 1 and 2
//         In-degree: [0, 0, 0, 2]
//         Queue = [1, 2]
//
// Step 2: Process 1, reduce in-degree of 3
//         In-degree: [0, 0, 0, 1]
//         Queue = [2]
//
// Step 3: Process 2, reduce in-degree of 3
//         In-degree: [0, 0, 0, 0]
//         Queue = [3]
//
// Step 4: Process 3
//         Queue = []
//
// Processed 4 courses = numCourses, so no cycle exists!
// One valid order: [0, 1, 2, 3]

// Test Cases:
// numCourses=2, [[1,0]] -> true
// numCourses=2, [[1,0],[0,1]] -> false (cycle)
// numCourses=4, [[1,0],[2,0],[3,1],[3,2]] -> true

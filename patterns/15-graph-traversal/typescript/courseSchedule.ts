// Course Schedule (LeetCode #207)
// Pattern: Graph Traversal (Topological Sort / Cycle Detection)
// Difficulty: Medium
// Link: https://leetcode.com/problems/course-schedule/

// Problem Statement:
// Determine if you can finish all courses given prerequisites.
// Return false if there's a circular dependency.

/**
 * DFS approach with cycle detection using colors.
 * Colors: 0 = unvisited, 1 = visiting (in current path), 2 = visited
 *
 * Time Complexity: O(V + E)
 * Space Complexity: O(V + E)
 *
 * @param numCourses - Number of courses
 * @param prerequisites - List of [course, prerequisite] pairs
 * @returns True if all courses can be finished
 */
function canFinishDFS(numCourses: number, prerequisites: number[][]): boolean {
  // Build adjacency list
  const graph: number[][] = Array.from({ length: numCourses }, () => []);

  for (const [course, prereq] of prerequisites) {
    graph[prereq].push(course);
  }

  // 0 = unvisited, 1 = visiting, 2 = visited
  const state = new Array(numCourses).fill(0);

  function hasCycle(course: number): boolean {
    if (state[course] === 1) {
      // Currently visiting - cycle detected
      return true;
    }
    if (state[course] === 2) {
      // Already visited and no cycle
      return false;
    }

    // Mark as visiting
    state[course] = 1;

    // Check all dependent courses
    for (const nextCourse of graph[course]) {
      if (hasCycle(nextCourse)) {
        return true;
      }
    }

    // Mark as visited
    state[course] = 2;
    return false;
  }

  // Check each course for cycles
  for (let course = 0; course < numCourses; course++) {
    if (hasCycle(course)) {
      return false;
    }
  }

  return true;
}

/**
 * BFS approach using Kahn's Algorithm (topological sort).
 * Process nodes with in-degree 0, reduce in-degrees of neighbors.
 *
 * Time Complexity: O(V + E)
 * Space Complexity: O(V + E)
 *
 * @param numCourses - Number of courses
 * @param prerequisites - List of [course, prerequisite] pairs
 * @returns True if all courses can be finished
 */
function canFinishBFS(numCourses: number, prerequisites: number[][]): boolean {
  // Build adjacency list and in-degree array
  const graph: number[][] = Array.from({ length: numCourses }, () => []);
  const inDegree = new Array(numCourses).fill(0);

  for (const [course, prereq] of prerequisites) {
    graph[prereq].push(course);
    inDegree[course]++;
  }

  // Start with courses that have no prerequisites
  const queue: number[] = [];
  for (let i = 0; i < numCourses; i++) {
    if (inDegree[i] === 0) {
      queue.push(i);
    }
  }

  let processedCount = 0;

  while (queue.length > 0) {
    const course = queue.shift()!;
    processedCount++;

    // Reduce in-degree of dependent courses
    for (const nextCourse of graph[course]) {
      inDegree[nextCourse]--;

      if (inDegree[nextCourse] === 0) {
        queue.push(nextCourse);
      }
    }
  }

  // If we processed all courses, there's no cycle
  return processedCount === numCourses;
}

/**
 * Course Schedule II (LeetCode #210) - Return the ordering of courses.
 *
 * @param numCourses - Number of courses
 * @param prerequisites - List of [course, prerequisite] pairs
 * @returns Valid course order, or empty array if impossible
 */
function findOrder(numCourses: number, prerequisites: number[][]): number[] {
  const graph: number[][] = Array.from({ length: numCourses }, () => []);
  const inDegree = new Array(numCourses).fill(0);

  for (const [course, prereq] of prerequisites) {
    graph[prereq].push(course);
    inDegree[course]++;
  }

  const queue: number[] = [];
  for (let i = 0; i < numCourses; i++) {
    if (inDegree[i] === 0) {
      queue.push(i);
    }
  }

  const result: number[] = [];

  while (queue.length > 0) {
    const course = queue.shift()!;
    result.push(course);

    for (const nextCourse of graph[course]) {
      inDegree[nextCourse]--;

      if (inDegree[nextCourse] === 0) {
        queue.push(nextCourse);
      }
    }
  }

  return result.length === numCourses ? result : [];
}

// Test Cases
function runTests(): void {
  // Test case 1: Simple dependency
  console.assert(canFinishDFS(2, [[1, 0]]) === true, "Test 1 failed");

  // Test case 2: Cycle
  console.assert(
    canFinishDFS(2, [
      [1, 0],
      [0, 1],
    ]) === false,
    "Test 2 failed"
  );

  // Test case 3: Multiple dependencies
  console.assert(
    canFinishDFS(4, [
      [1, 0],
      [2, 0],
      [3, 1],
      [3, 2],
    ]) === true,
    "Test 3 failed"
  );

  // Test BFS version
  console.assert(canFinishBFS(2, [[1, 0]]) === true, "BFS test 1 failed");
  console.assert(
    canFinishBFS(2, [
      [1, 0],
      [0, 1],
    ]) === false,
    "BFS test 2 failed"
  );

  // Test findOrder (Course Schedule II)
  const order = findOrder(4, [
    [1, 0],
    [2, 0],
    [3, 1],
    [3, 2],
  ]);
  console.assert(order.length === 4, "findOrder test 1 failed");
  console.assert(
    order.indexOf(0) < order.indexOf(1) && order.indexOf(0) < order.indexOf(2),
    "findOrder test 2 failed"
  );

  // Test findOrder with cycle
  const emptyOrder = findOrder(2, [
    [1, 0],
    [0, 1],
  ]);
  console.assert(emptyOrder.length === 0, "findOrder cycle test failed");

  console.log("All test cases passed!");
}

runTests();

export { canFinishDFS, canFinishBFS, findOrder };

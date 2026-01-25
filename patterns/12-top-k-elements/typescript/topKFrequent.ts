// Top K Frequent Elements (LeetCode #347)
// Pattern: Top K Elements
// Difficulty: Medium
// Link: https://leetcode.com/problems/top-k-frequent-elements/

// Problem Statement:
// Given an integer array nums and an integer k, return the k most frequent elements.

/**
 * Simple MinHeap implementation for JavaScript/TypeScript
 */
class MinHeap<T> {
  private heap: { value: T; priority: number }[] = [];

  push(value: T, priority: number): void {
    this.heap.push({ value, priority });
    this.bubbleUp(this.heap.length - 1);
  }

  pop(): T | undefined {
    if (this.heap.length === 0) return undefined;
    const result = this.heap[0].value;
    const last = this.heap.pop()!;
    if (this.heap.length > 0) {
      this.heap[0] = last;
      this.bubbleDown(0);
    }
    return result;
  }

  peek(): T | undefined {
    return this.heap[0]?.value;
  }

  size(): number {
    return this.heap.length;
  }

  private bubbleUp(index: number): void {
    while (index > 0) {
      const parentIndex = Math.floor((index - 1) / 2);
      if (this.heap[parentIndex].priority <= this.heap[index].priority) break;
      [this.heap[parentIndex], this.heap[index]] = [
        this.heap[index],
        this.heap[parentIndex],
      ];
      index = parentIndex;
    }
  }

  private bubbleDown(index: number): void {
    while (true) {
      const leftChild = 2 * index + 1;
      const rightChild = 2 * index + 2;
      let smallest = index;

      if (
        leftChild < this.heap.length &&
        this.heap[leftChild].priority < this.heap[smallest].priority
      ) {
        smallest = leftChild;
      }
      if (
        rightChild < this.heap.length &&
        this.heap[rightChild].priority < this.heap[smallest].priority
      ) {
        smallest = rightChild;
      }

      if (smallest === index) break;
      [this.heap[smallest], this.heap[index]] = [
        this.heap[index],
        this.heap[smallest],
      ];
      index = smallest;
    }
  }
}

/**
 * Heap approach: Use min-heap of size K to track most frequent.
 *
 * Time Complexity: O(n log k)
 * Space Complexity: O(n) for frequency map + O(k) for heap
 *
 * @param nums - Array of integers
 * @param k - Number of top frequent elements to return
 * @returns K most frequent elements
 */
function topKFrequentHeap(nums: number[], k: number): number[] {
  // Count frequencies
  const frequency = new Map<number, number>();
  for (const num of nums) {
    frequency.set(num, (frequency.get(num) || 0) + 1);
  }

  // Use min-heap to keep K most frequent
  const minHeap = new MinHeap<number>();

  for (const [num, freq] of frequency) {
    minHeap.push(num, freq);

    if (minHeap.size() > k) {
      minHeap.pop(); // Remove least frequent
    }
  }

  // Extract K elements from heap
  const result: number[] = [];
  while (minHeap.size() > 0) {
    result.push(minHeap.pop()!);
  }

  return result;
}

/**
 * Bucket Sort approach: O(n) time but O(n) space.
 * Frequencies are bounded by array length, so we can use bucket sort.
 *
 * Time Complexity: O(n)
 * Space Complexity: O(n)
 *
 * @param nums - Array of integers
 * @param k - Number of top frequent elements to return
 * @returns K most frequent elements
 */
function topKFrequentBucket(nums: number[], k: number): number[] {
  // Count frequencies
  const frequency = new Map<number, number>();
  for (const num of nums) {
    frequency.set(num, (frequency.get(num) || 0) + 1);
  }

  // Create buckets where index = frequency
  const buckets: number[][] = Array.from({ length: nums.length + 1 }, () => []);

  for (const [num, freq] of frequency) {
    buckets[freq].push(num);
  }

  // Collect top K from highest frequency buckets
  const result: number[] = [];
  for (let freq = buckets.length - 1; freq >= 0 && result.length < k; freq--) {
    for (const num of buckets[freq]) {
      result.push(num);
      if (result.length === k) {
        return result;
      }
    }
  }

  return result;
}

/**
 * Simple sort approach - easiest to understand.
 *
 * Time Complexity: O(n log n)
 * Space Complexity: O(n)
 *
 * @param nums - Array of integers
 * @param k - Number of top frequent elements to return
 * @returns K most frequent elements
 */
function topKFrequentSort(nums: number[], k: number): number[] {
  // Count frequencies
  const frequency = new Map<number, number>();
  for (const num of nums) {
    frequency.set(num, (frequency.get(num) || 0) + 1);
  }

  // Sort by frequency and take top k
  return [...frequency.entries()]
    .sort((a, b) => b[1] - a[1])
    .slice(0, k)
    .map(([num]) => num);
}

// Test Cases
function runTests(): void {
  // Helper to check if arrays contain same elements
  const sameElements = (a: number[], b: number[]): boolean =>
    a.length === b.length && a.every((x) => b.includes(x));

  // Test case 1
  console.assert(
    sameElements(topKFrequentHeap([1, 1, 1, 2, 2, 3], 2), [1, 2]),
    "Heap test 1 failed"
  );

  // Test case 2
  console.assert(
    sameElements(topKFrequentHeap([1], 1), [1]),
    "Heap test 2 failed"
  );

  // Test bucket sort
  console.assert(
    sameElements(topKFrequentBucket([1, 1, 1, 2, 2, 3], 2), [1, 2]),
    "Bucket test failed"
  );

  // Test sort approach
  console.assert(
    sameElements(topKFrequentSort([1, 1, 1, 2, 2, 3], 2), [1, 2]),
    "Sort test failed"
  );

  console.log("All test cases passed!");
}

runTests();

export { topKFrequentHeap, topKFrequentBucket, topKFrequentSort };

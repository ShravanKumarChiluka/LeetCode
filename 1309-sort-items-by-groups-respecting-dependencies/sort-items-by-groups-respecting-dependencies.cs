using System;
using System.Collections.Generic;

public class Solution {
    public int[] SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems) {
        // 1. Assign unique group IDs to ungrouped items (-1) starting from m
        int groupId = m;
        for (int i = 0; i < n; i++) {
            if (group[i] == -1) {
                group[i] = groupId++;
            }
        }

        // 2. Initialize graphs and in-degree arrays for both items and groups
        List<int>[] itemGraph = new List<int>[n];
        int[] itemIndegree = new int[n];
        for (int i = 0; i < n; i++) {
            itemGraph[i] = new List<int>();
        }

        List<int>[] groupGraph = new List<int>[groupId];
        int[] groupIndegree = new int[groupId];
        for (int i = 0; i < groupId; i++) {
            groupGraph[i] = new List<int>();
        }

        // 3. Build both dependency graphs
        for (int curr = 0; curr < n; curr++) {
            foreach (int prev in beforeItems[curr]) {
                // Item-level dependency: prev -> curr
                itemGraph[prev].Add(curr);
                itemIndegree[curr]++;

                // Group-level dependency: group[prev] -> group[curr] (if in different groups)
                if (group[prev] != group[curr]) {
                    groupGraph[group[prev]].Add(group[curr]);
                    groupIndegree[group[curr]]++;
                }
            }
        }

        // 4. Perform topological sort on both graphs
        List<int> sortedItems = TopologicalSort(itemGraph, itemIndegree, n);
        List<int> sortedGroups = TopologicalSort(groupGraph, groupIndegree, groupId);

        // If a cycle exists in either graph, no valid ordering is possible
        if (sortedItems.Count == 0 || sortedGroups.Count == 0) {
            return Array.Empty<int>();
        }

        // 5. Bucket the sorted items into their respective groups
        List<int>[] orderedGroups = new List<int>[groupId];
        for (int i = 0; i < groupId; i++) {
            orderedGroups[i] = new List<int>();
        }
        foreach (int item in sortedItems) {
            orderedGroups[group[item]].Add(item);
        }

        // 6. Flatten the buckets in the order of sortedGroups
        int[] result = new int[n];
        int idx = 0;
        foreach (int grp in sortedGroups) {
            foreach (int item in orderedGroups[grp]) {
                result[idx++] = item;
            }
        }

        return result;
    }

    private List<int> TopologicalSort(List<int>[] graph, int[] indegree, int totalNodes) {
        List<int> sorted = new List<int>();
        Queue<int> queue = new Queue<int>();

        for (int i = 0; i < totalNodes; i++) {
            if (indegree[i] == 0) {
                queue.Enqueue(i);
            }
        }

        while (queue.Count > 0) {
            int curr = queue.Dequeue();
            sorted.Add(curr);

            foreach (int next in graph[curr]) {
                indegree[next]--;
                if (indegree[next] == 0) {
                    queue.Enqueue(next);
                }
            }
        }

        return sorted.Count == totalNodes ? sorted : new List<int>();
    }
}

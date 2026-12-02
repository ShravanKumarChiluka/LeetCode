using System;
using System.Collections.Generic;

public class Solution {
    private int[] parent;

    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs) {
        int n = s.Length;
        parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }

        // 1. Group connected indices using Union-Find
        foreach (var pair in pairs) {
            Union(pair[0], pair[1]);
        }

        // 2. Collect indices and characters for each connected component
        var components = new Dictionary<int, List<int>>();
        for (int i = 0; i < n; i++) {
            int root = Find(i);
            if (!components.ContainsKey(root)) {
                components[root] = new List<int>();
            }
            components[root].Add(i);
        }

        // 3. Sort characters within each component and rebuild the string
        char[] result = new char[n];
        foreach (var indices in components.Values) {
            List<char> chars = new List<char>(indices.Count);
            foreach (int idx in indices) {
                chars.Add(s[idx]);
            }

            // Both indices (already sorted due to 0..n-1 loop) and chars are ordered
            chars.Sort();

            for (int i = 0; i < indices.Count; i++) {
                result[indices[i]] = chars[i];
            }
        }

        return new string(result);
    }

    private int Find(int x) {
        if (parent[x] != x) {
            parent[x] = Find(parent[x]); // Path compression
        }
        return parent[x];
    }

    private void Union(int x, int y) {
        int rootX = Find(x);
        int rootY = Find(y);
        if (rootX != rootY) {
            parent[rootX] = rootY;
        }
    }
}

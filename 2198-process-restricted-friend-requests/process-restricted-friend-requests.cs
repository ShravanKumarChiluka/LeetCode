public class Solution {
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        int[] parent = new int[n];
        int[] rank = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }

        int Find(int x) {
            if (parent[x] != x) {
                parent[x] = Find(parent[x]); // Path compression
            }
            return parent[x];
        }

        void Union(int rootX, int rootY) {
            if (rank[rootX] < rank[rootY]) {
                parent[rootX] = rootY;
            } else if (rank[rootX] > rank[rootY]) {
                parent[rootY] = rootX;
            } else {
                parent[rootY] = rootX;
                rank[rootX]++;
            }
        }

        bool[] result = new bool[requests.Length];

        for (int i = 0; i < requests.Length; i++) {
            int pu = Find(requests[i][0]);
            int pv = Find(requests[i][1]);

            if (pu == pv) {
                result[i] = true;
                continue;
            }

            bool isValid = true;
            foreach (var r in restrictions) {
                int px = Find(r[0]);
                int py = Find(r[1]);

                if ((pu == px && pv == py) || (pu == py && pv == px)) {
                    isValid = false;
                    break;
                }
            }

            result[i] = isValid;
            if (isValid) {
                Union(pu, pv);
            }
        }

        return result;
    }
}

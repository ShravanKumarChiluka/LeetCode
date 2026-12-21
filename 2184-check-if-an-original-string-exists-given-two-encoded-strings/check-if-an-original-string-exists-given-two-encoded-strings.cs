public class Solution {
    private bool?[,,] memo;
    private string s1, s2;
    private int n, m;

    public bool PossiblyEquals(string s1, string s2) {
        this.s1 = s1;
        this.s2 = s2;
        this.n = s1.Length;
        this.m = s2.Length;
        
        // diff ranges from -1000 to 1000, shifted by +1000 for 0-based indexing
        memo = new bool?[n + 1, m + 1, 2001];
        
        return Dfs(0, 0, 0);
    }

    private bool Dfs(int i, int j, int diff) {
        // Base case: both strings fully processed
        if (i == n && j == m) {
            return diff == 0;
        }

        if (memo[i, j, diff + 1000].HasValue) {
            return memo[i, j, diff + 1000].Value;
        }

        bool res = false;

        // Case 1: s1[i] is a digit -> try all valid consecutive digit lengths (up to 3)
        if (i < n && char.IsDigit(s1[i])) {
            int val = 0;
            for (int k = i; k < n && char.IsDigit(s1[k]); k++) {
                val = val * 10 + (s1[k] - '0');
                if (Dfs(k + 1, j, diff + val)) {
                    res = true;
                    break;
                }
            }
        }
        // Case 2: s2[j] is a digit -> try all valid consecutive digit lengths (up to 3)
        else if (j < m && char.IsDigit(s2[j])) {
            int val = 0;
            for (int k = j; k < m && char.IsDigit(s2[k]); k++) {
                val = val * 10 + (s2[k] - '0');
                if (Dfs(i, k + 1, diff - val)) {
                    res = true;
                    break;
                }
            }
        }
        // Case 3: diff > 0 means s1 has pending wildcard characters to match s2[j]
        else if (diff > 0) {
            if (j < m) {
                res = Dfs(i, j + 1, diff - 1);
            }
        }
        // Case 4: diff < 0 means s2 has pending wildcard characters to match s1[i]
        else if (diff < 0) {
            if (i < n) {
                res = Dfs(i + 1, j, diff + 1);
            }
        }
        // Case 5: diff == 0 and both current characters are letters
        else {
            if (i < n && j < m && s1[i] == s2[j]) {
                res = Dfs(i + 1, j + 1, 0);
            }
        }

        memo[i, j, diff + 1000] = res;
        return res;
    }
}

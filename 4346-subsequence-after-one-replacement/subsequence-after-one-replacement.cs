using System;

public class Solution {
    public bool CanMakeSubsequence(string s, string t) {
        int n = s.Length;
        int m = t.Length;
        
        if (n > m) return false;
        if (n == 1) return true;

        int[] pref = new int[n];
        int[] suff = new int[n];
        Array.Fill(pref, -1);
        Array.Fill(suff, -1);

        // Earliest match indices from left to right
        int i = 0, j = 0;
        while (i < n && j < m) {
            if (s[i] == t[j]) {
                pref[i] = j;
                i++;
            }
            j++;
        }

        // Already a subsequence without any replacement
        if (pref[n - 1] != -1) return true;

        // Latest match indices from right to left
        i = n - 1;
        j = m - 1;
        while (i >= 0 && j >= 0) {
            if (s[i] == t[j]) {
                suff[i] = j;
                i--;
            }
            j--;
        }

        // Replace s[0] (needs at least 1 char before suff[1])
        if (suff[1] > 0) return true;

        // Replace s[n - 1] (needs at least 1 char after pref[n - 2])
        if (pref[n - 2] != -1 && pref[n - 2] < m - 1) return true;

        // Replace s[k] for 0 < k < n - 1 (needs at least 1 char strictly between matches)
        for (int k = 1; k < n - 1; k++) {
            if (pref[k - 1] != -1 && suff[k + 1] != -1 && pref[k - 1] + 1 < suff[k + 1]) {
                return true;
            }
        }

        return false;
    }
}

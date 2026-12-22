using System;

public class Solution {
    public int MinDeletion(string s, int k) {
        int[] freq = new int[26];
        
        foreach (char c in s) {
            freq[c - 'a']++;
        }
        
        Array.Sort(freq);
        
        int deletions = 0;
        for (int i = 0; i < 26 - k; i++) {
            deletions += freq[i];
        }
        
        return deletions;
    }
}

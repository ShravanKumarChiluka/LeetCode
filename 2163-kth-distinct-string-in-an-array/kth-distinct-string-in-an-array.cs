using System.Collections.Generic;

public class Solution {
    public string KthDistinct(string[] arr, int k) {
        var counts = new Dictionary<string, int>();
        
        // Count occurrences of each string
        foreach (string s in arr) {
            if (counts.ContainsKey(s)) {
                counts[s]++;
            } else {
                counts[s] = 1;
            }
        }
        
        // Iterate through the array in original order to find the kth distinct string
        foreach (string s in arr) {
            if (counts[s] == 1) {
                k--;
                if (k == 0) {
                    return s;
                }
            }
        }
        
        return "";
    }
}

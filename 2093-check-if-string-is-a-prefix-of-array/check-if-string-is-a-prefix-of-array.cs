public class Solution {
    public bool IsPrefixString(string s, string[] words) {
        int sIdx = 0;

        foreach (string word in words) {
            foreach (char c in word) {
                // If s runs out of characters mid-word, or characters don't match
                if (sIdx == s.Length || s[sIdx] != c) {
                    return false;
                }
                sIdx++;
            }

            // If we matched all of s cleanly at the end of a word
            if (sIdx == s.Length) {
                return true;
            }
        }

        // All words were used, but s still has remaining characters
        return false;
    }
}

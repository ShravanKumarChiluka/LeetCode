public class Solution {
    public bool MatchReplacement(string s, string sub, char[][] mappings) {
        // 1. Precompute valid character transformations in an ASCII lookup table
        bool[,] canMap = new bool[128, 128];
        foreach (var map in mappings) {
            canMap[map[0], map[1]] = true;
        }

        int n = s.Length;
        int m = sub.Length;

        // 2. Slide `sub` over every possible starting index in `s`
        for (int i = 0; i <= n - m; i++) {
            bool isMatch = true;

            for (int j = 0; j < m; j++) {
                char sChar = s[i + j];
                char subChar = sub[j];

                // Characters must either already match or have a direct mapping
                if (sChar != subChar && !canMap[subChar, sChar]) {
                    isMatch = false;
                    break;
                }
            }

            if (isMatch) {
                return true;
            }
        }

        return false;
    }
}

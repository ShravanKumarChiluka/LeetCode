using System;
using System.Text;

public class Solution {
    public string ResultingString(string s) {
        StringBuilder sb = new StringBuilder();

        foreach (char c in s) {
            if (sb.Length > 0 && IsConsecutive(sb[sb.Length - 1], c)) {
                // Remove the previous character (pop from stack)
                sb.Length--;
            } else {
                // Add the current character (push to stack)
                sb.Append(c);
            }
        }

        return sb.ToString();
    }

    private bool IsConsecutive(char a, char b) {
        int diff = Math.Abs(a - b);
        // Adjacent in alphabet (diff == 1) or circular wrap-around 'a' and 'z' (diff == 25)
        return diff == 1 || diff == 25;
    }
}

public class Solution {
    public string ReplaceDigits(string s) {
        char[] chars = s.ToCharArray();
        
        for (int i = 1; i < chars.Length; i += 2) {
            int shift = chars[i] - '0';
            chars[i] = (char)(chars[i - 1] + shift);
        }
        
        return new string(chars);
    }
}

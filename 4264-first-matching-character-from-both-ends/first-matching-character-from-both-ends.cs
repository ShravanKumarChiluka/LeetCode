public class Solution {
    public int FirstMatchingIndex(string s) {
        int j = s.Length - 1;
        int i = 0;
        while(i<=j){
            if(s[i] == s[j]) return i;
            i++;
            j--;
        }
        return -1;
    }
}
public class Solution {
    public int SecondHighest(string s) {
        List<int> arr = new List<int>();
        foreach(char c in s){
            if(!char.IsLetter(c)){
                int digit = c - '0';
                if(!arr.Contains(digit)){
                    arr.Add(digit);
                }
            }
        }
        if(arr.Count <= 1){
            return -1;
        }
        arr.Sort();
        int secondLargest = arr[^2];
        return secondLargest;
    }
}
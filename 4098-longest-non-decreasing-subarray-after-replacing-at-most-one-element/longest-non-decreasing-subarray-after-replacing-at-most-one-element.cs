public class Solution {
    public int LongestSubarray(int[] nums) {
        int size = nums.Length, best = 1, prevLen = 0, idx = 0;
        while (idx < size) {
            int end = idx;
            while (end + 1 < size && nums[end] <= nums[end + 1]) end++;
            int curLen = end - idx + 1;
            best = Math.Max(best, Math.Min(size, curLen + 1));
            if (idx > 0 && (prevLen == 1 || curLen == 1 || nums[idx - 2] <= nums[idx] || nums[idx - 1] <= nums[idx + 1]))
                best = Math.Max(best, prevLen + curLen);
            prevLen = curLen;
            idx = end + 1;
        }
        return best;
    }
}

public class Solution {
    public int LongestArithmetic(int[] nums) {
        int size = nums.Length;
        if (size <= 2) return size;

        int[] pref = new int[size];
        int[] suff = new int[size];
        Array.Fill(pref, 2);
        Array.Fill(suff, 2);
        pref[0] = 1;
        suff[size - 1] = 1;

        for (int idx = 2; idx < size; idx++)
            if (nums[idx] - nums[idx - 1] == nums[idx - 1] - nums[idx - 2])
                pref[idx] = pref[idx - 1] + 1;

        for (int idx = size - 3; idx >= 0; idx--)
            if (nums[idx + 1] - nums[idx] == nums[idx + 2] - nums[idx + 1])
                suff[idx] = suff[idx + 1] + 1;

        int best = Math.Max(suff[1] + 1, pref[size - 2] + 1);

        for (int idx = 1; idx < size - 1; idx++) {
            best = Math.Max(best, Math.Max(pref[idx - 1] + 1, suff[idx + 1] + 1));
            long span = (long)nums[idx + 1] - nums[idx - 1];
            if (span % 2 != 0) continue;

            long step = span / 2;
            int total = 3;
            if (idx > 1 && nums[idx - 1] - nums[idx - 2] == step) total += pref[idx - 1] - 1;
            if (idx < size - 2 && nums[idx + 2] - nums[idx + 1] == step) total += suff[idx + 1] - 1;
            best = Math.Max(best, total);
        }
        return best;
    }
}

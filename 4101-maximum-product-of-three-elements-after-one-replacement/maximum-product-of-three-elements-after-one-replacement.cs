using System;

public class Solution {
    public long MaxProduct(int[] nums) {
        long max1 = long.MinValue, max2 = long.MinValue;
        long min1 = long.MaxValue, min2 = long.MaxValue;

        foreach (int num in nums) {
            // Track top 2 largest
            if (num > max1) {
                max2 = max1;
                max1 = num;
            } else if (num > max2) {
                max2 = num;
            }

            // Track top 2 smallest
            if (num < min1) {
                min2 = min1;
                min1 = num;
            } else if (num < min2) {
                min2 = num;
            }
        }

        long limit = 100000L;

        // Option 1: Replace a third element with +10^5 and pick the two largest
        long cand1 = max1 * max2 * limit;
        
        // Option 2: Replace a third element with +10^5 and pick the two smallest (most negative)
        long cand2 = min1 * min2 * limit;
        
        // Option 3: Replace a third element with -10^5 and pick the largest and smallest
        long cand3 = max1 * min1 * (-limit);

        return Math.Max(cand1, Math.Max(cand2, cand3));
    }
}

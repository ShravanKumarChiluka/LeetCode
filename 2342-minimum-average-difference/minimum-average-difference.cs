using System;

public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length;
        long totalSum = 0;
        
        // 1. Calculate total sum using 'long' to prevent overflow
        foreach (int num in nums) {
            totalSum += num;
        }

        long leftSum = 0;
        long minDiff = long.MaxValue;
        int minIndex = 0;

        for (int i = 0; i < n; i++) {
            leftSum += nums[i];
            long rightSum = totalSum - leftSum;

            // Average of first (i + 1) elements
            long leftAvg = leftSum / (i + 1);

            // Average of last (n - i - 1) elements (0 if no elements remain)
            int rightCount = n - i - 1;
            long rightAvg = (rightCount == 0) ? 0 : (rightSum / rightCount);

            long diff = Math.Abs(leftAvg - rightAvg);

            // Strictly '<' ensures we keep the smallest index in case of a tie
            if (diff < minDiff) {
                minDiff = diff;
                minIndex = i;
            }
        }

        return minIndex;
    }
}

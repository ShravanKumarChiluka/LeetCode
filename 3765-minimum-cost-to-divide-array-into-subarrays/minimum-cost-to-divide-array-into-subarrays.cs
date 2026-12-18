using System;

public class Solution {
    public long MinimumCost(int[] nums, int[] cost, int k) {
        int n = nums.Length;
        long[] prefixNums = new long[n + 1];
        long[] prefixCost = new long[n + 1];

        for (int i = 0; i < n; i++) {
            prefixNums[i + 1] = prefixNums[i] + nums[i];
            prefixCost[i + 1] = prefixCost[i] + cost[i];
        }

        // dp[i] = minimum cost to divide subarray nums[i..n-1]
        long[] dp = new long[n + 1];
        Array.Fill(dp, long.MaxValue);
        dp[n] = 0;

        for (int i = n - 1; i >= 0; i--) {
            long remainingCostSum = prefixCost[n] - prefixCost[i];
            
            for (int j = i; j < n; j++) {
                long subarrayCostSum = prefixCost[j + 1] - prefixCost[i];
                long currentCost = prefixNums[j + 1] * subarrayCostSum + (long)k * remainingCostSum;
                
                if (dp[j + 1] != long.MaxValue) {
                    dp[i] = Math.Min(dp[i], currentCost + dp[j + 1]);
                }
            }
        }

        return dp[0];
    }
}

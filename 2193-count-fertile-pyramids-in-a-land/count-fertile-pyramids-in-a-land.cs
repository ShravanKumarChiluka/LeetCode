public class Solution {
    public int CountPyramids(int[][] grid) {
        int m = grid.Length;
        int n = grid[0].Length;
        
        int[][] reversed = new int[m][];
        for (int i = 0; i < m; i++) {
            reversed[i] = (int[])grid[m - 1 - i].Clone();
        }
        
        int[][] copy = new int[m][];
        for (int i = 0; i < m; i++) {
            copy[i] = (int[])grid[i].Clone();
        }
        
        return Count(copy) + Count(reversed);
    }
    
    private int Count(int[][] dp) {
        int m = dp.Length;
        int n = dp[0].Length;
        int total = 0;
        
        for (int i = m - 2; i >= 0; i--) {
            for (int j = 1; j < n - 1; j++) {
                if (dp[i][j] == 1) {
                    dp[i][j] = Math.Min(dp[i + 1][j - 1], Math.Min(dp[i + 1][j], dp[i + 1][j + 1])) + 1;
                    total += dp[i][j] - 1;
                }
            }
        }
        
        return total;
    }
}

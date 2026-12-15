using System;
using System.Collections.Generic;

public class Solution {
    public int[][] FindFarmland(int[][] land) {
        int m = land.Length;
        int n = land[0].Length;
        var result = new List<int[]>();

        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (land[r][c] != 1) continue;

                // Find the bottom-right corner of the rectangular group
                int r2 = r;
                while (r2 + 1 < m && land[r2 + 1][c] == 1) {
                    r2++;
                }

                int c2 = c;
                while (c2 + 1 < n && land[r][c2 + 1] == 1) {
                    c2++;
                }

                // Mark the entire rectangle as visited so it isn't recounted
                for (int i = r; i <= r2; i++) {
                    for (int j = c; j <= c2; j++) {
                        land[i][j] = 0;
                    }
                }

                result.Add(new int[] { r, c, r2, c2 });
                c = c2; // Skip to the end of this rectangle on the current row
            }
        }

        return result.ToArray();
    }
}

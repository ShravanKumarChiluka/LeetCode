public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] diff = new int[n + 1];

        for (int i = 0; i < n; i++) {
            int v = lights[i];
            if (v > 0) {
                int left = Math.Max(0, i - v);
                int right = Math.Min(n - 1, i + v);
                diff[left]++;
                diff[right + 1]--;
            }
        }

        int isLit = 0;
        int darkCount = 0;
        int additionalBulbs = 0;

        for (int i = 0; i < n; i++) {
            isLit += diff[i];
            if (isLit == 0) {
                darkCount++;
            } else {
                additionalBulbs += (darkCount + 2) / 3;
                darkCount = 0;
            }
        }

        additionalBulbs += (darkCount + 2) / 3;
        return additionalBulbs;
    }
}

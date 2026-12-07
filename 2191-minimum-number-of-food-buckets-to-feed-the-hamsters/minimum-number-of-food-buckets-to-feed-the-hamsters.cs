public class Solution {
    public int MinimumBuckets(string hamsters) {
        int n = hamsters.Length;
        int buckets = 0;

        for (int i = 0; i < n; i++) {
            if (hamsters[i] == 'H') {
                // If there's already a bucket right before this hamster, it's fed.
                if (i > 0 && hamsters[i - 1] == 'B') {
                    continue;
                }

                // Prefer placing a bucket at i + 1 so it can also feed a hamster at i + 2.
                if (i + 1 < n && hamsters[i + 1] == '.') {
                    buckets++;
                    i += 2; // Skip i + 1 (bucket) and i + 2 (fed if 'H').
                }
                // Otherwise, place a bucket on the left if empty.
                else if (i > 0 && hamsters[i - 1] == '.') {
                    buckets++;
                }
                // No valid empty spot on either side means it's impossible.
                else {
                    return -1;
                }
            }
        }

        return buckets;
    }
}

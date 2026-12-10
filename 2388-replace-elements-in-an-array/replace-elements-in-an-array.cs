public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        Dictionary<int, int> numToIndex = new Dictionary<int, int>(nums.Length);
        
        // 1. Store the initial index of every number in nums
        for (int i = 0; i < nums.Length; i++) {
            numToIndex[nums[i]] = i;
        }
        
        // 2. Process each replacement in O(1) time
        foreach (int[] op in operations) {
            int oldVal = op[0];
            int newVal = op[1];
            
            int index = numToIndex[oldVal];
            nums[index] = newVal;
            
            // Update the dictionary with the new value's position
            numToIndex.Remove(oldVal);
            numToIndex[newVal] = index;
        }
        
        return nums;
    }
}

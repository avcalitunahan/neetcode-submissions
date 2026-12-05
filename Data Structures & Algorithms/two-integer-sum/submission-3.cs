public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var numsD = new Dictionary <int, int>();
        for (int i = 0; i < nums.Length; i++){
            int needed =  target - nums[i];
            if(numsD.ContainsKey(needed)) return new int [] {numsD[needed], i};
            numsD[nums[i]]= i;
        }
        return Array.Empty<int>();
    }
}

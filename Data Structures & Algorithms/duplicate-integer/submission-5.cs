public class Solution {
    public bool hasDuplicate(int[] nums) {
        for (int i = 0; i < nums.Length; i++){
            for(int j = 0; j < i; j++){
                if (nums[i] == nums[j]){
                    return true;
                }
            }
       }
    return false;
    }
}
public class Solution {
    public bool hasDuplicate(int[] nums) {
        Array.Sort(nums);
        int duplicate  = 0 ;
        for(int i = 0 ; i < nums.Length - 1 ; i++){
            if(nums[i] == nums[i + 1]){
                duplicate ++;
            }
        }
        if(duplicate != 0 ){
            return true;
        }else{
            return false;
        }
    }
}
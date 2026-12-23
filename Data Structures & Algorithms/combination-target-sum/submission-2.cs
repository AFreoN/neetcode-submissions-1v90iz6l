public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        List<List<int>> res = new List<List<int>>();
        List<int> combo = new List<int>();
        dfs(0,0);
        return res;

        void dfs(int sum, int depth)
        {
            if(sum == target)
            {
                res.Add(new List<int>(combo));
                return;
            }

            if(sum > target || depth >= nums.Length) return;

            combo.Add(nums[depth]);
            dfs(sum + nums[depth], depth);
            combo.RemoveAt(combo.Count - 1);
            dfs(sum, depth + 1);
        }
    }
}

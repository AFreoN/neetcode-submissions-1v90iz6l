public class Solution {
    public int MaxArea(int[] heights) {
        int max = 0;
        int l = 0, r = heights.Length - 1;

        while(l < r)
        {
            if(heights[l] < heights[r])
            {
                max = Math.Max(max, heights[l] * (r - l));
                l++;
            }
            else
            {
                max = Math.Max(max, heights[r] * (r - l));
                r--;
            }
        }

        return max;
    }
}

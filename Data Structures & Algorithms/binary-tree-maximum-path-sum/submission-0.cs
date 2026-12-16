/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public int MaxPathSum(TreeNode root) {
        int max = int.MinValue;
        dfs(root);
        return max;

        int dfs(TreeNode node)
        {
            if(node == null) return 0;

            int left = Math.Max(dfs(node.left), 0);
            int right = Math.Max(dfs(node.right), 0);

            max = Math.Max(left + right + node.val, max);

            return Math.Max(left, right) + node.val;
        }
    }
}

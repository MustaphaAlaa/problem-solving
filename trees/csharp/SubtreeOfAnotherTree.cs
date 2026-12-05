//Leetcode 572
// trees

public class SubtreeOfAnotherTree
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;

        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }

    public bool IsSubtree(TreeNode root, TreeNode subRoot)
    {
        if (root is null || subRoot is null)
            return root is null && subRoot is null;

        if (root.val == subRoot.val)
        {
            if (checkTheSubroot(root, subRoot) > int.MinValue)
                return true;
        }

        var left = IsSubtree(root.left, subRoot);

        if (left)
            return true;

        var right = IsSubtree(root.right, subRoot);

        if (right)
            return true;

        return false;
    }

    private int checkTheSubroot(TreeNode root, TreeNode subRoot)
    {
        if (root is null && subRoot is null)
            return 1;

        if (root is null || subRoot is null)
            return int.MinValue;

        if (root.val != subRoot.val)
            return int.MinValue;

        var l = checkTheSubroot(root.left, subRoot.left);

        if (l == int.MinValue)
            return int.MinValue;

        var r = checkTheSubroot(root.right, subRoot.right);
       
        if (r == int.MinValue)
            return int.MinValue;

        return 1;
    }
}

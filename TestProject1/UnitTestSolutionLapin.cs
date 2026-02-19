using System;
using System.Collections.Generic;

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

public class Solution
{
    public int MinDepth(TreeNode root)
    {
        if (root == null)
        {
            return 0;
        }

        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        int depth = 1;

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();

                // Check if it's a leaf node
                if (node.left == null && node.right == null)
                {
                    return depth;
                }

                if (node.left != null)
                {
                    queue.Enqueue(node.left);
                }
                if (node.right != null)
                {
                    queue.Enqueue(node.right);
                }
            }
            depth++;
        }

        return depth; // This line is technically unreachable for non-empty trees
    }
}

class TestProgram
{
    public virtual void Main()
    {
        Solution solution = new Solution();

        // Test 1: Empty tree
        Console.WriteLine($"Empty tree: {solution.MinDepth(null)} (expected: 0)");

        // Test 2: Single node
        TreeNode single = new TreeNode(1);
        Console.WriteLine($"Single node: {solution.MinDepth(single)} (expected: 1)");

        // Test 3: Example 1
        TreeNode root1 = new TreeNode(3);
        root1.left = new TreeNode(9);
        root1.right = new TreeNode(20);
        root1.right.left = new TreeNode(15);
        root1.right.right = new TreeNode(7);
        Console.WriteLine($"Example 1: {solution.MinDepth(root1)} (expected: 2)");

        // Test 4: Example 2 (right-skewed)
        TreeNode root2 = new TreeNode(2);
        root2.right = new TreeNode(3);
        root2.right.right = new TreeNode(4);
        root2.right.right.right = new TreeNode(5);
        root2.right.right.right.right = new TreeNode(6);
        Console.WriteLine($"Example 2: {solution.MinDepth(root2)} (expected: 5)");

        // Test 5: Early leaf on right
        TreeNode root3 = new TreeNode(1);
        root3.left = new TreeNode(2);
        root3.right = new TreeNode(3);
        root3.left.left = new TreeNode(4);
        root3.left.right = new TreeNode(5);
        Console.WriteLine($"Early leaf on right: {solution.MinDepth(root3)} (expected: 2)");

        // Test 6: Both leaves at same depth (but deeper)
        TreeNode root4 = new TreeNode(1);
        root4.left = new TreeNode(2);
        root4.right = new TreeNode(3);
        root4.left.left = new TreeNode(4);
        root4.right.right = new TreeNode(5);
        Console.WriteLine($"Both leaves at depth 3: {solution.MinDepth(root4)} (expected: 3)");
    }
}

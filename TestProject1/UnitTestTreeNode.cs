using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
namespace TestProject1;

public class UnitTestTreeNode
{
    [Test]
    public void Test_ConvertBST()
    {
        TreeNode root = new TreeNode(4);
        root.left = new TreeNode(1);
        root.right = new TreeNode(6);
        root.left.left = new TreeNode(0);
        root.left.right = new TreeNode(2);
        root.right.left = new TreeNode(5);
        root.right.right = new TreeNode(7);
        root.left.right.right = new TreeNode(3);
        root.right.right.right = new TreeNode(8);
       
    }
}



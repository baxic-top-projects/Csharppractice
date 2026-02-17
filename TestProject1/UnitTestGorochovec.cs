using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestGorochovec
{
    [Test]
    public void ConvertBST_TransformsToGreaterTree()
    {
        var converter = new Gorochovec();
        //      2
        //     / \
        //    1   3
        var root = new Program.TreeNode(2,
            new Program.TreeNode(1),
            new Program.TreeNode(3));

        var result = converter.ConvertBST(root);

        // Greater sum tree values:
        // node 3 -> 3
        // node 2 -> 2 + 3 = 5
        // node 1 -> 1 + 2 + 3 = 6
        Assert.That(result.val, Is.EqualTo(5));
        Assert.That(result.left.val, Is.EqualTo(6));
        Assert.That(result.right.val, Is.EqualTo(3));
    }
}


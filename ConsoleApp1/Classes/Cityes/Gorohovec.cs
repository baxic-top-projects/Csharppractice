namespace Program;

public class Gorochovec
{
    private int sum = 0;
    protected Citizen cit = new  Gorohovchanen();
    

    public TreeNode ConvertBST(TreeNode root)
    {
        if (root == null)
        {
            return null;
        }
        ConvertBST(root.right);
        sum += root.val;
        root.val = sum;
        ConvertBST(root.left);
        return root;
    }
    public void UseGorohovchane()
    {
        Console.WriteLine($"Житель Гороховца: {cit.Name}");
        cit.Sleep();
    }
    public int CompareVersionsViaGorohovchane(string version1, string version2)
    {
        if (cit is Gorohovchanen goro)
            return goro.CompareVersion(version1, version2);
        return 0;
    }
}
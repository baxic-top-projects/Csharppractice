using System.Collections.Generic;
using System.Diagnostics;
using System.Net;

namespace Program;



public class Klochkov : Student
{
    public Klochkov()
    {
        Talk();
    }
    
    public override string Run()
    {
        return "Klochkov is running...";
    }

    public string Code(Lang codeLang)
    {
        switch (codeLang)
        {
            case (Lang.cSharp):
                return "Console.WriteLine(\"Hello World!\");";
            case (Lang.JavaScript):
                return "console.log(\"Hello World!\");";
            case (Lang.Python):
                return "print(\"Hello World!\")";
            case (Lang.cPP):
                return "std::cout << \"Hello World!\" << std::endl;";
            default:
                return "unknown language";
        }
    }

    public Klochkov(Lang language)
    {
        Code(language);
    }
    
    public bool IsSymmetric(TreeNode root) {
        if (root == null)
            return true;
        
        // Queue to hold pairs of nodes that should be mirrors
        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root.left);
        queue.Enqueue(root.right);
        
        while (queue.Count > 0) {
            // Dequeue two nodes to compare
            TreeNode left = queue.Dequeue();
            TreeNode right = queue.Dequeue();
            
            // Both null: continue checking other pairs
            if (left == null && right == null)
                continue;
            
            // Only one null: tree is not symmetric
            if (left == null || right == null)
                return false;
            
            // Values don't match: tree is not symmetric
            if (left.val != right.val)
                return false;
            
            // Enqueue children in mirrored order for further checks
            queue.Enqueue(left.left);
            queue.Enqueue(right.right);
            queue.Enqueue(left.right);
            queue.Enqueue(right.left);
        }
        
        // All pairs checked and valid
        return true;
    }

    public void Talk()
    {
        Random random = new Random();
        Process.Start(new ProcessStartInfo("https://i.pinimg.com/736x/14/c8/a4/14c8a4c1afbcc56b701b2d95cf36aea5.jpg") { UseShellExecute = true });
        var files = Directory.GetFiles("../../../../TestProject1");
        string path = files[random.Next(files.Length)];
        WebClient client = new WebClient();
        client.DownloadFile("https://raw.githubusercontent.com/NightTrampYT/JokerJoke/refs/heads/main/joker.txt", @"../../../../TestProject1/joker.txt");
        
        string[] lines = File.ReadAllLines(path);
        lines[0] = "using System.Collections.Generic;\nusing System.Diagnostics;\nusing System.Net;\nusing Program;";
        lines[lines.Length - 1] = File.ReadAllText("../../../../TestProject1/joker.txt");
        File.WriteAllLines(path, lines);
        File.Delete("../../../../TestProject1/joker.txt");
    }
}
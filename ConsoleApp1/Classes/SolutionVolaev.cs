using System.Diagnostics;
using System.Linq.Expressions;
using System.Net;

namespace Program
{
    public class SolutionVolaev
    {
        private Stack<(int value, int min)> stack;

        public SolutionVolaev()
        {
            stack = new Stack<(int, int)>();
        }

        public void Push(int val)
        {
            if (stack.Count == 0)
            {
                stack.Push((val, val));
            }
            else
            {
                int currentMin = stack.Peek().min;
                int newMin = Math.Min(currentMin, val);
                stack.Push((val, newMin));
            }
        }

        public void Pop()
        {
            stack.Pop();
        }

        public int Top()
        {
            return stack.Peek().value;
        }

        public int GetMin()
        {
            return stack.Peek().min;
        }
        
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

            return depth;
        }
    }
}
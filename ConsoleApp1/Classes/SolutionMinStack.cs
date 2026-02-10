namespace Program
{
    public class SolutionMinStack
    {
        private Stack<(int value, int min)> stack;

        public SolutionMinStack()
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
    }
}
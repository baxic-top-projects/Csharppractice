namespace Program
{
    public class Pripyat : Citizen
    {
        public class City
        {
            public object Landmark { get; set; }
            public object River { get; set; }
            public object Park { get; set; }

            public string ResidentName { get; set; } = "Сашка креосан";

            public void WalkInCity()
            {
            }

            public bool CheckBrackets(string text)
            {
                var stack = new Stack<char>();
                var pairs = new Dictionary<char, char>
                {
                    { ')', '(' },
                    { ']', '[' },
                    { '}', '{' }
                };

                foreach (char c in text)
                {
                    if (pairs.ContainsKey(c))
                    {
                        if (stack.Count == 0 || stack.Pop() != pairs[c])
                        {
                            return false;
                        }
                    }
                    else if (pairs.ContainsValue(c))
                    {
                        stack.Push(c);
                    }
                }
                return stack.Count == 0;
            }

            public void ShowInfo()
            {
            }
        }

        public override void Sleep()
        {
            throw new NotImplementedException();
        }
    }
}
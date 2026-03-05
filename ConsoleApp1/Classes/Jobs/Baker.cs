namespace Program;

public class Baker : Jobs
{
    public override string Works()
    {
        return "Baker";
    }
    
    public bool IsValid(string s)
    {
        if (string.IsNullOrEmpty(s))
            return false;
            
        Stack<char> stack = new Stack<char>();
        
        foreach (char c in s)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else
            {
                if (stack.Count == 0)
                    return false;
                    
                char top = stack.Pop();
                
                if ((c == ')' && top != '(') ||
                    (c == ']' && top != '[') ||
                    (c == '}' && top != '{'))
                {
                    return false;
                }
            }
        }
        
        return stack.Count == 0;
    }
}
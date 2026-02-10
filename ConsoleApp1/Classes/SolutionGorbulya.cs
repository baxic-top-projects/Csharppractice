using System.Text;

namespace Program;

public class SolutionGorbulya
{
    public IList<string> GenerateParenthesis(int n)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        Generate(result, sb, n, n);
        return result;
    }

    private void Generate(List<string> result, StringBuilder sb, int open, int close)
    {
        // Если все скобки использованы
        if (open == 0 && close == 0)
        {
            result.Add(sb.ToString());
            return;
        }

        // Можем добавить открывающую скобку
        if (open > 0)
        {
            sb.Append('(');
            Generate(result, sb, open - 1, close);
            sb.Remove(sb.Length - 1, 1); // Откат
        }

        // Можем добавить закрывающую скобку, если есть открывающие для закрытия
        if (close > open)
        {
            sb.Append(')');
            Generate(result, sb, open, close - 1);
            sb.Remove(sb.Length - 1, 1); // Откат
        }
    }
}
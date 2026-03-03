namespace ConsoleApp1.Classes.Items;

public class Vga
{
    public int HIndex(int[] citations)
    {
        Array.Sort(citations);
        int n = citations.Length;

        for (int i = 0; i < n; i++)
        {
            int h = n - i;
            if (citations[i] >= h)
            {
                return h;
            }
        }

        return 0;
    }
}

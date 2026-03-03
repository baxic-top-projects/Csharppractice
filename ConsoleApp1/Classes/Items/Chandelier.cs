namespace Program;

public class Chandelier : Item
{
    public Chandelier(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "c";
    }
    
    public int Reverse(int x)
    {
        int reversed = 0;

        while (x != 0)
        {
            int digit = x % 10;
            x /= 10;

            try
            {
                // Use checked to catch overflow exceptions
                reversed = checked(reversed * 10 + digit);
            }
            catch (OverflowException)
            {
                return 0;
            }
        }

        return reversed;
    }
}
namespace Program;

public class Bed : Item
{
    public Bed(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "d";
    }
    
    public bool IsComfortable(int size)
    {
        return size > 180;
    }
    
    public int CalculateSleepHours(int hours)
    {
        int result = 0;

        while (hours > 0)
        {
            int hour = hours % 10;
            hours /= 10;

            try
            {
                result = checked(result * 10 + hour);
            }
            catch (OverflowException)
            {
                return 8;
            }
        }

        return result;
    }
}
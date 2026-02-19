namespace Program;

public class Gorohovchanen : Citizen
{
    public Gorohovchanen()
    {
        Random rnd = new Random();
        this.Name = GorohovecImena[rnd.Next(0, GorohovecImena.Count)].ToString();
    }
    public int CompareVersion(string version1, string version2)
    {
        int i = 0, j = 0;
        int n1 = version1.Length, n2 = version2.Length;
        while (i < n1 || j < n2)
        {
            int num1 = 0;
            int num2 = 0;
            while (i < n1 && version1[i] != '.')
            {
                num1 = num1 * 10 + (version1[i] - '0');
                i++;
            }
            while (j < n2 && version2[j] != '.')
            {
                num2 = num2 * 10 + (version2[j] - '0');
                j++;
            }
            if (num1 < num2)
            {
                return -1;
            }

            if (num1 > num2)
            {
                return 1;
            }
            i++;
            j++;
        }

        return 0;
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Сургута не существет");
    }
    
    public static List<string>GorohovecImena= new List<string>()
    {
        "noname",
        "Hto-to2",
        "chel",
        "chel2",
    };
}

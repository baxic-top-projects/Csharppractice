namespace Program;

public class Sochinec : Citizen
{
    public Sochinec()
    {
        Random rnd = new Random();
        this.Name = SochinskieImena[rnd.Next(0, SochinskieImena.Count)].ToString();
    }
    
    public override void Sleep()
    {
        Console.WriteLine("Сочинцы спят");
    }
    
    public static List<string> SochinskieImena = new List<string>()
    {
        "Петя Петров",
        "Басков",
        "Алеша Попович",
        "Путин",
        "Василий Шуйский"
    };
    
    public int CompareVersion(string version1, string version2)
    {
        int i = 0, j = 0;
        int n1 = version1.Length, n2 = version2.Length;

        // Continue while there are characters left in either string
        while (i < n1 || j < n2)
        {
            int num1 = 0;
            int num2 = 0;

            // Parse the next revision number from version1
            while (i < n1 && version1[i] != '.')
            {
                num1 = num1 * 10 + (version1[i] - '0');
                i++;
            }

            // Parse the next revision number from version2
            while (j < n2 && version2[j] != '.')
            {
                num2 = num2 * 10 + (version2[j] - '0');
                j++;
            }

            // Compare the parsed revision numbers
            if (num1 < num2)
            {
                return -1;
            }

            if (num1 > num2)
            {
                return 1;
            }

            // Move pointers past the dot '.'
            i++;
            j++;
        }

        return 0;
    }
}
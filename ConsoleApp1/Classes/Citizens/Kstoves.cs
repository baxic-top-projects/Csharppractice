namespace Program;

public class Kstoves : Citizen
{
<<<<<<< Updated upstream
    public Kstoves()
=======
    public Kstoves(int i)
>>>>>>> Stashed changes
    {
        Random rnd = new Random();
        this.Name = KstovskieImena[rnd.Next(0, KstovskieImena.Count)].ToString();
    }
    
<<<<<<< Updated upstream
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
    

    public override void Sleep()
    {
        Console.WriteLine($"{Name} из Кстово спит.");
    }

    public static List<string> KstovskieImena = new List<string>()
    {
        "Алексей",
        "Мария",
        "Дмитрий",
        "Друн",
        "Всеволод",
        "Ч"
    };
=======
    public override void Sleep()
    {
        Console.WriteLine("Кстовцы спят спят");
    }
    
    public static List<string> KstovskieImena = new List<string>()
    {
        "Петя Петров",
        "Басков",
        "Алеша Попович",
        "Путин",
        "Василий Шуйский"
    };
    
>>>>>>> Stashed changes
}
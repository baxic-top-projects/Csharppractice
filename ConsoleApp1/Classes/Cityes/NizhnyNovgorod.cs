using System;
using System.Collections.Generic;
using System.Text;

namespace Program;

public class NizhnyNovgorod
{
    // Композиция: город имеет жителей
    public Nizhegorodec Resident { get; set; }

    public NizhnyNovgorod()
    {
        Resident = new Nizhegorodec();
    }

    public string FractionToDecimal(int numerator, int denominator)
    {
        // Handle division by zero (though problem guarantees denominator != 0)
        if (denominator == 0)
        {
            return "";
        }

        // Handle numerator = 0
        if (numerator == 0)
        {
            return "0";
        }

        StringBuilder result = new StringBuilder();

        // Handle negative sign
        if ((numerator < 0) ^ (denominator < 0))
        {
            result.Append("-");
        }

        // Convert to long to handle overflow when converting to positive
        long num = Math.Abs((long)numerator);
        long den = Math.Abs((long)denominator);

        // Integer part
        long integerPart = num / den;
        result.Append(integerPart);

        // Remainder
        long remainder = num % den;

        // If no remainder, we're done
        if (remainder == 0)
        {
            return result.ToString();
        }

        // Decimal part
        result.Append(".");

        Dictionary<long, int> remainderPositions = new Dictionary<long, int>();

        while (remainder != 0)
        {
            // If we've seen this remainder before, we've found a repeating cycle
            if (remainderPositions.ContainsKey(remainder))
            {
                int position = remainderPositions[remainder];
                result.Insert(position, "(");
                result.Append(")");
                break;
            }

            // Store the position of this remainder
            remainderPositions[remainder] = result.Length;

            // Perform long division
            remainder *= 10;
            long digit = remainder / den;
            result.Append(digit);
            remainder = remainder % den;
        }

        return result.ToString();
    }

    public void ShowResident()
    {
        Console.WriteLine($"Город: Нижний Новгород");
        Console.WriteLine($"Житель: {Resident.Name}");
        Resident.Sleep();
    }
}


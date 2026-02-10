namespace Program;

public class Calculator
{ 
    public static int Add(int x, int y) => x + y; 
    public static int Subtract(int x, int y) => x - y;
    
    public int[] PlusOne(int[] digits)
    {
        // Начинаем с последней цифры
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            if (digits[i] < 9)
            {
                digits[i]++;
                return digits;
            }
            digits[i] = 0;
        }

        // Все цифры были 9
        int[] newDigits = new int[digits.Length + 1];
        newDigits[0] = 1;
        return newDigits;
    }
}

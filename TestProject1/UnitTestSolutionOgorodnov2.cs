namespace Program
{
    public class Solution
    {
        public double MyPow(double x, int n)
        {
            // Ваша реализация здесь
            if (n == 0) return 1.0;
            
            long power = n;
            
            if (power < 0)
            {
                x = 1 / x;
                power = -power;
            }
            
            double result = 1.0;
            double currentProduct = x;
            
            while (power > 0)
            {
                if ((power & 1) == 1)
                {
                    result *= currentProduct;
                }
                
                currentProduct *= currentProduct;
                power >>= 1;
            }
            
            return result;
        }
    }
}
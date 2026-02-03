namespace Program;

public class SolutionKlochkov {
    public int Reverse(int x) {
        int reversed = 0;
        
        while (x != 0) {
            int digit = x % 10;
            x /= 10;
            
            try {
                // Use checked to catch overflow exceptions
                reversed = checked(reversed * 10 + digit);
            }
            catch (OverflowException) {
                return 0;
            }
        }
        
        return reversed;
    }
}
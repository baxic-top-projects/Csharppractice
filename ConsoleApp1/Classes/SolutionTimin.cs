using System;
using System.Collections.Generic;

namespace  Program;

public class SolutionTimin {
    public bool IsHappy(int n) {
        
        HashSet<int> seen = new HashSet<int>();
        
        while (n != 1 && !seen.Contains(n)) {
            seen.Add(n); 
            n = GetNext(n); 
        }
        
        return n == 1;
    }
    
    
    private int GetNext(int n) {
        int sum = 0;
        while (n > 0) {
            int digit = n % 10; 
            sum += digit * digit;
            n /= 10; 
        }
        return sum;
    }
}
namespace Program;

public class Kuryer : Jobs
{
    public override string Works()
    {
        return "Kuryer";
    }
    
    public int BinaryGap(int n) {
        
        string binary = Convert.ToString(n, 2);
        List<int> positions = new List<int>();
        
        
        for (int i = 0; i < binary.Length; i++) {
            if (binary[i] == '1') {
                positions.Add(i);
            }
        }
        
       
        if (positions.Count < 2) {
            return 0;
        }
        
      
        int maxDistance = 0;
        for (int i = 1; i < positions.Count; i++) {
            int distance = positions[i] - positions[i - 1];
            maxDistance = Math.Max(maxDistance, distance);
        }
        
        return maxDistance;
    }
}
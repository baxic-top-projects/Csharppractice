namespace Program;

public class Monitor : Item
{
    public Monitor(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "m";
    }

    public void Rotate(int[][] matrix)
    {
        int n = matrix.Length;
        
        for (int i = 0; i < n / 2; i++) {
            for (int j = i; j < n - 1 - i; j++) {
                // Store top element
                int temp = matrix[i][j];
                
                // Move left to top
                matrix[i][j] = matrix[n - 1 - j][i];
                
                // Move bottom to left
                matrix[n - 1 - j][i] = matrix[n - 1 - i][n - 1 - j];
                
                // Move right to bottom
                matrix[n - 1 - i][n - 1 - j] = matrix[j][n - 1 - i];
                
                // Move top (stored) to right
                matrix[j][n - 1 - i] = temp;
            }
        }
    }
}

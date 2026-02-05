namespace Program;

public class SolutionRusova
{
    public int val;
    public SolutionRusova left;
    public SolutionRusova right;
    public SolutionRusova(int val=0, SolutionRusova left=null, SolutionRusova right=null) {
        this.val = val;
        this.left = left;
        this.right = right;
        
    }
}
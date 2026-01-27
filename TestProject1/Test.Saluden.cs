namespace TestProject1;

public class Test_Saluden;


[TestFixture]
public class Tests
{
    private Solution s = new();
    
    [Test]
    public void Test()
    {
        Assert.AreEqual(new[]{1,2,4}, s.PlusOne(new[]{1,2,3}));
        Assert.AreEqual(new[]{4,3,2,2}, s.PlusOne(new[]{4,3,2,1}));
        Assert.AreEqual(new[]{1,0}, s.PlusOne(new[]{9}));
        Assert.AreEqual(new[]{1,0,0,0}, s.PlusOne(new[]{9,9,9}));
        Assert.AreEqual(new[]{2,0,0}, s.PlusOne(new[]{1,9,9}));
    }
}

public class Solution
{
    public int[] PlusOne(int[] d)
    {
        for (int i = d.Length - 1; i >= 0; i--)
        {
            if (d[i]++ < 9) return d;
            d[i] = 0;
        }
        var r = new int[d.Length + 1];
        r[0] = 1;
        return r;
    }
}
using Program;

namespace TestProject1;

public class UnitTestMonitor
{
    [Test]
    public void Test_Monitor_Take()
    {
        Item monitor = new Program.Monitor("plastic", 2, 1);
        var result = monitor.Take();
        Assert.AreEqual("m", result);
    }

    [Test]
    public void Test_Monitor_Rotate_3x3()
    {
        var monitor = new Program.Monitor("plastic", 2, 1);
        int[][] matrix = new int[][]
        {
            new int[] { 1, 2, 3 },
            new int[] { 4, 5, 6 },
            new int[] { 7, 8, 9 }
        };

        monitor.Rotate(matrix);

        Assert.AreEqual(7, matrix[0][0]);
        Assert.AreEqual(4, matrix[0][1]);
        Assert.AreEqual(1, matrix[0][2]);
        Assert.AreEqual(8, matrix[1][0]);
        Assert.AreEqual(5, matrix[1][1]);
        Assert.AreEqual(2, matrix[1][2]);
        Assert.AreEqual(9, matrix[2][0]);
        Assert.AreEqual(6, matrix[2][1]);
        Assert.AreEqual(3, matrix[2][2]);
    }

    [Test]
    public void Test_Monitor_Rotate_2x2()
    {
        var monitor = new Program.Monitor("plastic", 2, 1);
        int[][] matrix = new int[][]
        {
            new int[] { 1, 2 },
            new int[] { 3, 4 }
        };

        monitor.Rotate(matrix);

        Assert.AreEqual(3, matrix[0][0]);
        Assert.AreEqual(1, matrix[0][1]);
        Assert.AreEqual(4, matrix[1][0]);
        Assert.AreEqual(2, matrix[1][1]);
    }

    [Test]
    public void Test_Monitor_Rotate_1x1()
    {
        var monitor = new Program.Monitor("plastic", 2, 1);
        int[][] matrix = new int[][]
        {
            new int[] { 1 }
        };

        monitor.Rotate(matrix);

        Assert.AreEqual(1, matrix[0][0]);
    }
}

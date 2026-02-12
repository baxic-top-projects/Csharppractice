using Program;

namespace TestProject1;

public class Test_MinStack
{
    [Test]
    public void Test_PushPopMin()
    {
        SolutionMinStack stack = new SolutionMinStack();
        stack.Push(5);
        stack.Push(3);
        stack.Push(7);
        stack.Push(2);
        Assert.AreEqual(2, stack.GetMin(), "Минимум должен быть 2 после добавления 2");
        stack.Pop();
        Assert.AreEqual(7, stack.Top(), "Верхний элемент должен быть 7 после Pop()");
        Assert.AreEqual(3, stack.GetMin(), "Минимум должен быть 3 после удаления 2");
        stack.Push(-1);
        Assert.AreEqual(-1, stack.GetMin(), "Минимум должен быть -1 после добавления -1");
    }
}
using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestYurtaKazakha
{
    [Test]
    public void AddTwoNumbers_SumsLinkedListNumbers()
    {
        var yurta = new Yurta_Kazakha();

        // 342 -> 2 -> 4 -> 3
        var l1 = new ListNode(2, new ListNode(4, new ListNode(3)));
        // 465 -> 5 -> 6 -> 4
        var l2 = new ListNode(5, new ListNode(6, new ListNode(4)));

        var result = yurta.AddTwoNumbers(l1, l2);

        // 807 -> 7 -> 0 -> 8
        Assert.That(result.val, Is.EqualTo(7));
        Assert.That(result.next!.val, Is.EqualTo(0));
        Assert.That(result.next.next!.val, Is.EqualTo(8));
        Assert.That(result.next.next.next, Is.Null);
    }
}


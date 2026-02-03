using System.Diagnostics;
using System.Threading;

namespace Program;

public class Yurta_Kazakha : Room
{
    public override string Exist()
    {
        Process.Start(new ProcessStartInfo("https://www.myinstants.com/media/sounds/eee-kutak-bash.mp3") { UseShellExecute = true });
        Thread.Sleep(100);
        Process.Start(new ProcessStartInfo("https://i.pinimg.com/736x/83/7c/65/837c656dba6e9b79bb17776dc9f0c306.jpg") { UseShellExecute = true });
        Thread.Sleep(200);
        return "exist";
    }
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        var dummy = new ListNode(0);
        var cur = dummy;
        int carry = 0;

        while (l1 != null || l2 != null || carry != 0)
        {
            int sum = carry;

            if (l1 != null)
            {
                sum += l1.val;
                l1 = l1.next;
            }

            if (l2 != null)
            {
                sum += l2.val;
                l2 = l2.next;
            }

            carry = sum / 10;
            cur.next = new ListNode(sum % 10);
            cur = cur.next;
        }

        return dummy.next;
    }
}
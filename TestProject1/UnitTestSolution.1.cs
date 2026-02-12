using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Program;
using System.Diagnostics;
using System.Net;

namespace TestProject1;

public class SolutionTests
{
    private Yurta_Kazakha solution = new Yurta_Kazakha();


    private ListNode CreateLinkedList(IEnumerable<int> values)
    {
        ListNode dummy = new ListNode(0);
        ListNode current = dummy;

        foreach (var val in values)
        {
            current.next = new ListNode(val);
            current = current.next;
        }

        return dummy.next;
    }


    private List<int> ToList(ListNode node)
    {
        var list = new List<int>();
        while (node != null)
        {
            list.Add(node.val);
            node = node.next;
        }

        return list;
    }
}



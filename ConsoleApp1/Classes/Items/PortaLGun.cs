namespace Program;

public class PortaLGun : Item
{
    public PortaLGun(string material, int width, int weight)
    {
        base.material = material;
        base.width = width;
        base.weight = weight;
    }

    public override string Take()
    {
        return "67";

    }
    
    public class ListNode {
        public int val;
        public ListNode next;
        public ListNode(int x) {
            val = x;
            next = null;
        }
    }

    public class Solution {
        public bool HasCycle(ListNode head) {
            
            if (head == null || head.next == null) {
                return false;
            }

            ListNode slow = head;      
            ListNode fast = head;      

            
            while (fast != null && fast.next != null) {
                slow = slow.next;         
                fast = fast.next.next;    

               
                if (slow == fast) {
                    return true;
                }
            }

           
            return false;
        }
    }
}
namespace MiddleOf_TheLinkedList
{
    internal class Program
    {

        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
            }
        }
        public static ListNode MiddleNode(ListNode head)
        {
            ListNode currentNode = head;
            var middleNodeIndex = -1;
            int nodeLen = 0;

            while (currentNode != null)
            {
                nodeLen++;
                currentNode = currentNode.next;
            }

            if (nodeLen % 2 != 0)
                middleNodeIndex = (nodeLen - 1) / 2;
            else
                middleNodeIndex = nodeLen / 2;

            
            if (middleNodeIndex == 0) return head;
            currentNode = head;
            var index = 0;
            while (currentNode!=null)
            {
                if(index == middleNodeIndex) return currentNode;
                else
                    currentNode = currentNode.next;

                index++;
            }

            return null;
        }

        static void Main(string[] args)
        {
            ListNode head = new ListNode(1,new ListNode(2,new ListNode(3,new ListNode(4,new ListNode(5,new ListNode(6))))));

            var ResultNode = MiddleNode(head);




            Console.WriteLine("Hello, World!");
        }
    }
}

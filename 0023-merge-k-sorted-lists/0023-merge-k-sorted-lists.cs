
public class Solution {
    public ListNode MergeKLists(ListNode[] lists) {
        PriorityQueue<ListNode, int> pq = new PriorityQueue<ListNode, int>();

        foreach (ListNode node in lists) {
            if (node != null) {
                pq.Enqueue(node, node.val);
            }
        }

        ListNode dummy = new ListNode(0);
        ListNode current = dummy;

        while (pq.Count > 0) {
            ListNode smallest = pq.Dequeue();

            current.next = smallest;
            current = current.next;

            if (smallest.next != null) {
                pq.Enqueue(smallest.next, smallest.next.val);
            }
        }

        return dummy.next;
    }
}

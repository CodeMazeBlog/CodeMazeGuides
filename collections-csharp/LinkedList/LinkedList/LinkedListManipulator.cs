namespace LinkedList
{
    public class LinkedListManipulator
    {
        public void ManipulateLinkedList()
        {
            var linkedList = new LinkedList<int>();

            AddFirst(linkedList);
            PrintLinkedList(linkedList);

            Find(linkedList);

            AddAfter(linkedList);
            PrintLinkedList(linkedList);

            AddBefore(linkedList);
            PrintLinkedList(linkedList);

            AddLast(linkedList);
            PrintLinkedList(linkedList);

            Remove(linkedList);
            PrintLinkedList(linkedList);

            Clear(linkedList);
        }

        public void AddFirst(LinkedList<int> linkedList)
        {
            linkedList.AddFirst(1);
            linkedList.AddFirst(new LinkedListNode<int>(2));
        }

        public void Find(LinkedList<int> linkedList)
        {
            var node = linkedList.Find(2);
        }

        public static void AddAfter(LinkedList<int> linkedList)
        {
            var nodeWithTwo = linkedList.Find(2);
            if (nodeWithTwo is not null)
                linkedList.AddAfter(nodeWithTwo, 3);
        }

        public static void AddBefore(LinkedList<int> linkedList)
        {
            var nodeWithOne = linkedList.Find(1);
            if (nodeWithOne is not null)
                linkedList.AddBefore(nodeWithOne, 4);
        }

        public void AddLast(LinkedList<int> linkedList)
        {
            linkedList.AddLast(5);
        }

        public void Remove(LinkedList<int> linkedList)
        {
            linkedList.Remove(1);
        }

        public void Clear(LinkedList<int> linkedList)
        {
            linkedList.Clear();
        }

        public void PrintLinkedList(LinkedList<int> list)
        {
            Console.WriteLine($"==> {string.Join(" ==> ", list)}");
        }
    }
}

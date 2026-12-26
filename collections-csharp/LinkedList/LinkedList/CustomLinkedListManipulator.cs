using LinkedList.CustomImplementation;

namespace LinkedList
{
    public class CustomLinkedListManipulator
    {
        public void ManipulateLinkedList()
        {
            var customLinkedList = new CustomLinkedList<int>();

            AddFirst(customLinkedList);
            Find(customLinkedList);
            AddAfter(customLinkedList);
            AddBefore(customLinkedList);
            AddLast(customLinkedList);
            Remove(customLinkedList);
            PrintLinkedList(customLinkedList);

            Clear(customLinkedList);

            RemoveFirstNode();
        }

        public CustomLinkedList<int> RemoveFirstNode()
        {
            var customList = new CustomLinkedList<int>();
            customList.AddFirst(new Node<int>(3));
            customList.AddFirst(new Node<int>(2));
            customList.AddFirst(new Node<int>(1));

            customList.Remove(1);

            Console.WriteLine($"==> {string.Join(" ==> ", customList.Select(item => item.Value))}");
            Console.WriteLine($"Count: {customList.Count}, first value: {customList.First?.Value}");

            return customList;
        }

        private void AddFirst(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.AddFirst(1);
            customLinkedList.AddFirst(new Node<int>(2));
        }

        private void Find(CustomLinkedList<int> customLinkedList)
        {
            var node = customLinkedList.Find(2);
        }

        public static void AddAfter(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.AddAfter(3, 2);
        }

        public void AddBefore(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.AddBefore(4, 1);
        }

        public void AddLast(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.AddLast(5);
        }

        public void Remove(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.Remove(1);
        }

        public void Clear(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.Clear();
        }

        public void PrintLinkedList(CustomLinkedList<int> customLinkedList)
        {
            customLinkedList.PrintElements();
        }
    }
}

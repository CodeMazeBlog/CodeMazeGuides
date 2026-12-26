namespace LinkedList
{
    public class RecentPages
    {
        public void Run()
        {
            Console.WriteLine(string.Join(", ", ReopenHomeWithList()));
            Console.WriteLine(string.Join(", ", ReopenHomeWithLinkedList()));
        }

        public List<string> ReopenHomeWithList()
        {
            List<string> recentPages = ["blog", "pricing", "home"];

            recentPages.Remove("home");
            recentPages.Insert(0, "home");

            return recentPages;
        }

        public LinkedList<string> ReopenHomeWithLinkedList()
        {
            var linkedPages = new LinkedList<string>();
            var nodesByPage = new Dictionary<string, LinkedListNode<string>>();

            foreach (var page in new[] { "home", "pricing", "blog" })
            {
                nodesByPage[page] = linkedPages.AddFirst(page);
            }

            var home = nodesByPage["home"];
            linkedPages.Remove(home);
            linkedPages.AddFirst(home);

            return linkedPages;
        }
    }
}

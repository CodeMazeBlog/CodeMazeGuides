namespace UsingTrieForPatternSearch
{
    public class Trie
    {
        private readonly TrieNode _root = new TrieNode();

        public void AddWord(string word)
        {
            var node = _root;

            foreach (char c in word)
            {
                if (!node.Children.ContainsKey(c))
                    node.Children[c] = new TrieNode();

                node = node.Children[c];
            }

            node.IsWord = true;
        }

        public bool Search(string word)
        {
            var node = _root;

            foreach (char c in word)
            {
                if (!node.Children.ContainsKey(c))
                    return false;

                node = node.Children[c];
            }

            return node.IsWord;
        }

        public bool ContainsPattern(string text)
        {
            for (int start = 0; start < text.Length; start++)
            {
                var node = _root;

                for (int i = start; i < text.Length; i++)
                {
                    if (!node.Children.TryGetValue(text[i], out var next))
                        break;

                    node = next;

                    if (node.IsWord)
                        return true;
                }
            }

            return false;
        }

        public List<string> GetWordsWithPrefix(string prefix)
        {
            var words = new List<string>();
            var node = _root;

            foreach (char c in prefix)
            {
                if (!node.Children.TryGetValue(c, out var next))
                    return words;

                node = next;
            }

            CollectWords(node, prefix, words);

            return words;
        }

        private static void CollectWords(TrieNode node, string word, List<string> words)
        {
            if (node.IsWord)
                words.Add(word);

            foreach (var (c, child) in node.Children)
                CollectWords(child, word + c, words);
        }
    }
}

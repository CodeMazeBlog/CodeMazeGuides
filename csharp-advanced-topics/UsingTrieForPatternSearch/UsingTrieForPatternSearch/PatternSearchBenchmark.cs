using BenchmarkDotNet.Attributes;

namespace UsingTrieForPatternSearch
{
    [InProcess]
    public class PatternSearchBenchmark
    {
        private const string _text = "abcdefghijklmnopqrstuvwxyz";
        private const string _pattern = "cd";
        private const int _iterations = 1000000;
        private readonly Trie _trie = new Trie();

        [GlobalSetup]
        public void Setup()
        {
            _trie.AddWord(_pattern);
        }

        [Benchmark]
        public int TrieSearch()
        {
            var found = 0;

            for (int i = 0; i < _iterations; i++)
            {
                if (_trie.ContainsPattern(_text))
                    found++;
            }

            return found;
        }

        [Benchmark]
        public int HashSetSearch()
        {
            var found = 0;

            for (int i = 0; i < _iterations; i++)
            {
                if (HashSetPatternSearcher.Search(_text, _pattern))
                    found++;
            }

            return found;
        }

        [Benchmark]
        public int ListSearch()
        {
            var found = 0;

            for (int i = 0; i < _iterations; i++)
            {
                if (ListPatternSearcher.Search(_text, _pattern))
                    found++;
            }

            return found;
        }

        [Benchmark]
        public int SortedListSearch()
        {
            var found = 0;

            for (int i = 0; i < _iterations; i++)
            {
                if (SortedListPatternSearcher.Search(_text, _pattern))
                    found++;
            }

            return found;
        }

        [Benchmark]
        public int StringContainsSearch()
        {
            var found = 0;

            for (int i = 0; i < _iterations; i++)
            {
                if (_text.Contains(_pattern, StringComparison.Ordinal))
                    found++;
            }

            return found;
        }
    }
}

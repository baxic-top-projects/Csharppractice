namespace ConsoleApp1.Classes.Items;

public class WordDictionary
{
    private class TrieNode
    {
        public TrieNode[] Children = new TrieNode[26];
        public bool IsEndOfWord = false;
        public string? Word = null;
    }

    private readonly TrieNode root;

    public WordDictionary()
    {
        root = new TrieNode();
    }

    public void AddWord(string word)
    {
        TrieNode node = root;
        foreach (char c in word)
        {
            int index = c - 'a';
            if (node.Children[index] == null)
            {
                node.Children[index] = new TrieNode();
            }
            node = node.Children[index];
        }
        node.IsEndOfWord = true;
        node.Word = word;
    }

    public bool Search(string word)
    {
        return SearchHelper(word, 0, root);
    }

    private bool SearchHelper(string word, int pos, TrieNode node)
    {
        if (pos == word.Length)
        {
            return node.IsEndOfWord;
        }

        if (word[pos] != '.')
        {
            int index = word[pos] - 'a';
            return node.Children[index] != null &&
                   SearchHelper(word, pos + 1, node.Children[index]);
        }
        else
        {
            if (AllDotsRemaining(word, pos))
            {
                return HasAnyWordOfLength(node, word.Length - pos);
            }

            for (int i = 0; i < 26; i++)
            {
                if (node.Children[i] != null &&
                    SearchHelper(word, pos + 1, node.Children[i]))
                {
                    return true;
                }
            }
            return false;
        }
    }

    private bool AllDotsRemaining(string word, int pos)
    {
        for (int i = pos; i < word.Length; i++)
        {
            if (word[i] != '.') return false;
        }
        return true;
    }

    private bool HasAnyWordOfLength(TrieNode node, int remainingLength)
    {
        if (remainingLength == 0)
        {
            return node.IsEndOfWord;
        }

        for (int i = 0; i < 26; i++)
        {
            if (node.Children[i] != null &&
                HasAnyWordOfLength(node.Children[i], remainingLength - 1))
            {
                return true;
            }
        }
        return false;
    }
}

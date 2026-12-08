namespace prove_06;

public class Translator
{
    private readonly Dictionary<string, string> _words = new();

    public void AddWord(string fromWord, string toWord)
    {
        _words[fromWord] = toWord;
    }

    public string Translate(string fromWord)
    {
        return _words.TryGetValue(fromWord, out var translation) ? translation : "???";
    }
}

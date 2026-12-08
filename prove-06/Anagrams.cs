namespace prove_06;

public static class Anagrams
{
    public static bool IsAnagram(string word1, string word2)
    {
        var letters1 = word1.Where(c => !char.IsWhiteSpace(c))
            .Select(char.ToUpperInvariant);
        var letters2 = word2.Where(c => !char.IsWhiteSpace(c))
            .Select(char.ToUpperInvariant);

        var counts = new Dictionary<char, int>();

        foreach (var letter in letters1)
            counts[letter] = counts.GetValueOrDefault(letter) + 1;

        foreach (var letter in letters2)
        {
            if (!counts.TryGetValue(letter, out var count))
                return false;

            if (count == 1)
                counts.Remove(letter);
            else
                counts[letter] = count - 1;
        }

        return counts.Count == 0;
    }
}

namespace prove_06;

public static class CensusData
{
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>();

        // First check the supplied path, then the application output directory.
        var path = File.Exists(filename)
            ? filename
            : Path.Combine(AppContext.BaseDirectory, filename);

        // When tests run from their own project directory, the data file is
        // located beside the referenced prove-06 project.
        if (!File.Exists(path))
        {
            path = Path.GetFullPath(Path.Combine(
                Directory.GetCurrentDirectory(), "..", "prove-06", filename));
        }

        foreach (var line in File.ReadLines(path))
        {
            var fields = line.Split(',');
            if (fields.Length <= 3)
                continue;

            var degree = fields[3].Trim();
            if (degree.Length == 0)
                continue;

            degrees[degree] = degrees.GetValueOrDefault(degree) + 1;
        }

        return degrees;
    }
}

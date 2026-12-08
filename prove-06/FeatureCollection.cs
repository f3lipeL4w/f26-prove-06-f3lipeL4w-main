using System.Text.Json.Serialization;

namespace prove_06;

public class FeatureCollection
{
    [JsonPropertyName("features")]
    public List<EarthquakeFeature> Features { get; set; } = new();
}

public class EarthquakeFeature
{
    [JsonPropertyName("properties")]
    public EarthquakeProperties Properties { get; set; } = new();
}

public class EarthquakeProperties
{
    [JsonPropertyName("mag")]
    public double? Mag { get; set; }

    [JsonPropertyName("place")]
    public string? Place { get; set; }
}

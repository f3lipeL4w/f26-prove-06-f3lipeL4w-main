using System.Globalization;
using System.Text.Json;

namespace prove_06;

public static class EarthquakesService
{
    public static List<string> EarthquakeDailySummary()
    {
        const string url = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";

        using var client = new HttpClient();
        var json = client.GetStringAsync(url).GetAwaiter().GetResult();

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var featureCollection = JsonSerializer.Deserialize<FeatureCollection>(json, options);

        if (featureCollection?.Features is null)
            return new List<string>();

        return featureCollection.Features
            .Where(feature => feature.Properties.Place is not null)
            .Select(feature =>
            {
                var properties = feature.Properties;
                var magnitude = properties.Mag?.ToString(CultureInfo.InvariantCulture) ?? "null";
                return $"{properties.Place} - Mag {magnitude}";
            })
            .ToList();
    }
}

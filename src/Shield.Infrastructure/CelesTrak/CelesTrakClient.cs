using System.Globalization;
using Shield.Application.Ingestion;
using Shield.Domain.Catalog;

namespace Shield.Infrastructure.CelesTrak;

public sealed class CelesTrakClient(HttpClient httpClient) : ICelesTrakClient
{
    private const string NotUpdatedMessage = "GP data has not updated since your last successful";

    public async Task<IReadOnlyCollection<Tle>> FetchGroupTlesAsync(string group, CancellationToken cancellationToken)
    {
        var endpoint = $"https://celestrak.org/NORAD/elements/gp.php?GROUP={Uri.EscapeDataString(group)}&FORMAT=TLE";
        using var response = await httpClient.GetAsync(endpoint, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden &&
                body.Contains(NotUpdatedMessage, StringComparison.OrdinalIgnoreCase))
            {
                throw new CelesTrakGroupNotUpdatedException(group, body.Trim());
            }

            throw new InvalidOperationException($"CelesTrak returned {(int)response.StatusCode}: {body.Trim()}");
        }

        return ParseTles(group, body);
    }

    private static IReadOnlyCollection<Tle> ParseTles(string group, string content)
    {
        var lines = content
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => line.Length > 0)
            .ToArray();

        if (lines.Length % 3 != 0)
        {
            throw new InvalidOperationException($"CelesTrak returned an invalid TLE payload for group '{group}'.");
        }

        var tles = new List<Tle>(lines.Length / 3);
        for (var i = 0; i < lines.Length; i += 3)
        {
            var name = lines[i];
            var line1 = lines[i + 1];
            var line2 = lines[i + 2];

            if (!line1.StartsWith("1 ", StringComparison.Ordinal) ||
                !line2.StartsWith("2 ", StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Invalid TLE entry for group '{group}' at line {i + 1}.");
            }

            tles.Add(new Tle
            {
                Group = group,
                NoradId = line1.Substring(2, 5).Trim(),
                Name = name,
                Line1 = line1,
                Line2 = line2,
                Inclination = ParseDouble(line2, 8, 8),
                Eccentricity = ParseImpliedDecimal(line2, 26, 7),
                MeanMotion = ParseDouble(line2, 52, 11)
            });
        }

        return tles;
    }

    private static double ParseDouble(string value, int startIndex, int length)
    {
        return double.Parse(value.Substring(startIndex, length).Trim(), CultureInfo.InvariantCulture);
    }

    private static double ParseImpliedDecimal(string value, int startIndex, int length)
    {
        var raw = value.Substring(startIndex, length).Trim();
        return double.Parse($"0.{raw}", CultureInfo.InvariantCulture);
    }
}

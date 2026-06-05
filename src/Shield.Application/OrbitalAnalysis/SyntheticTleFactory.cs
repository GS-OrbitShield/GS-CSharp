using System.Globalization;
using Shield.Domain.Catalog;

namespace Shield.Application.OrbitalAnalysis;

public sealed class SyntheticTleFactory
{
    private const string SyntheticGroup = "synthetic";
    private const string SyntheticNoradId = "99999";

    public Tle Create(SyntheticTargetOptions target)
    {
        Validate(target);

        var epoch = FormatEpoch(target.EpochUtc);
        var eccentricity = FormatEccentricity(target.Eccentricity);
        var line1WithoutChecksum =
            $"1 {SyntheticNoradId}U 26001A   {epoch}  .00000000  00000-0  00000-0 0  000";
        var line2WithoutChecksum = string.Create(CultureInfo.InvariantCulture,
            $"2 {SyntheticNoradId} {target.InclinationDeg,8:0.0000} {NormalizeAngle(target.RaanDeg),8:0.0000} {eccentricity} {NormalizeAngle(target.ArgumentOfPerigeeDeg),8:0.0000} {NormalizeAngle(target.MeanAnomalyDeg),8:0.0000} {target.MeanMotionRevPerDay,11:0.00000000}00000");

        return new Tle
        {
            Group = SyntheticGroup,
            NoradId = SyntheticNoradId,
            Name = target.Name,
            Line1 = AppendChecksum(line1WithoutChecksum),
            Line2 = AppendChecksum(line2WithoutChecksum),
            Inclination = target.InclinationDeg,
            Eccentricity = target.Eccentricity,
            MeanMotion = target.MeanMotionRevPerDay
        };
    }

    private static void Validate(SyntheticTargetOptions target)
    {
        if (string.IsNullOrWhiteSpace(target.Name))
        {
            throw new InvalidOperationException("Synthetic target name is required.");
        }

        if (target.EpochUtc == default)
        {
            throw new InvalidOperationException("Synthetic target epoch is required.");
        }

        if (target.InclinationDeg is < 0 or > 180)
        {
            throw new InvalidOperationException("Synthetic target inclination must be between 0 and 180 degrees.");
        }

        if (target.Eccentricity is < 0 or >= 1)
        {
            throw new InvalidOperationException("Synthetic target eccentricity must be greater than or equal to 0 and less than 1.");
        }

        if (target.MeanMotionRevPerDay <= 0)
        {
            throw new InvalidOperationException("Synthetic target mean motion must be greater than zero.");
        }
    }

    private static string FormatEpoch(DateTime epochUtc)
    {
        var utc = epochUtc.Kind == DateTimeKind.Utc ? epochUtc : epochUtc.ToUniversalTime();
        var year = utc.Year % 100;
        var dayOfYear = utc.DayOfYear + utc.TimeOfDay.TotalDays;
        return string.Create(CultureInfo.InvariantCulture, $"{year:00}{dayOfYear:000.00000000}");
    }

    private static string FormatEccentricity(double eccentricity)
    {
        var scaled = (int)Math.Round(eccentricity * 10_000_000, MidpointRounding.AwayFromZero);
        if (scaled >= 10_000_000)
        {
            throw new InvalidOperationException("Synthetic target eccentricity is too high for TLE formatting.");
        }

        return scaled.ToString("0000000", CultureInfo.InvariantCulture);
    }

    private static double NormalizeAngle(double degrees)
    {
        var normalized = degrees % 360;
        return normalized < 0 ? normalized + 360 : normalized;
    }

    private static string AppendChecksum(string line)
    {
        var checksum = 0;
        foreach (var character in line)
        {
            if (char.IsDigit(character))
            {
                checksum += character - '0';
            }
            else if (character == '-')
            {
                checksum += 1;
            }
        }

        return line + checksum % 10;
    }
}

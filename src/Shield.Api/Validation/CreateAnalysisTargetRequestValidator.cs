using Shield.Api.Contracts;

namespace Shield.Api.Validation;

public static class CreateAnalysisTargetRequestValidator
{
    public static IReadOnlyCollection<string> Validate(CreateAnalysisTargetRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add("Target name is required.");
        }

        if (request.EpochUtc == default)
        {
            errors.Add("Target epoch is required.");
        }
        else if (request.EpochUtc.Kind != DateTimeKind.Utc)
        {
            errors.Add("Target epoch must be provided in UTC.");
        }

        AddFiniteRangeError(
            errors,
            request.InclinationDeg,
            "Target inclination",
            minInclusive: 0,
            maxInclusive: 180);

        AddFiniteRangeError(
            errors,
            request.Eccentricity,
            "Target eccentricity",
            minInclusive: 0,
            maxExclusive: 1);

        if (!double.IsFinite(request.MeanMotionRevPerDay) ||
            request.MeanMotionRevPerDay <= 0)
        {
            errors.Add("Target mean motion must be greater than zero.");
        }

        AddAngleError(errors, request.RaanDeg, "Target RAAN");
        AddAngleError(errors, request.ArgumentOfPerigeeDeg, "Target argument of perigee");
        AddAngleError(errors, request.MeanAnomalyDeg, "Target mean anomaly");

        return errors;
    }

    private static void AddAngleError(List<string> errors, double value, string label)
    {
        AddFiniteRangeError(
            errors,
            value,
            label,
            minInclusive: 0,
            maxInclusive: 360);
    }

    private static void AddFiniteRangeError(
        List<string> errors,
        double value,
        string label,
        double minInclusive,
        double? maxInclusive = null,
        double? maxExclusive = null)
    {
        if (!double.IsFinite(value))
        {
            errors.Add($"{label} must be a finite number.");
            return;
        }

        if (value < minInclusive)
        {
            errors.Add($"{label} must be greater than or equal to {minInclusive}.");
            return;
        }

        if (maxInclusive.HasValue && value > maxInclusive.Value)
        {
            errors.Add($"{label} must be less than or equal to {maxInclusive.Value}.");
        }

        if (maxExclusive.HasValue && value >= maxExclusive.Value)
        {
            errors.Add($"{label} must be less than {maxExclusive.Value}.");
        }
    }
}

namespace Shield.Application.OrbitalAnalysis;

public readonly record struct GeoPoint(
    double LatitudeDeg,
    double LongitudeDeg,
    double AltitudeKm);

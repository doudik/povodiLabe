namespace PovodiLabe.Web.Models
{
    public sealed class Station
    {
        public string Id { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string River { get; init; } = string.Empty;
        public string Basin { get; init; } = string.Empty; // e.g., Labe
        public double? Latitude { get; init; }
        public double? Longitude { get; init; }
        public Measurement? LatestMeasurement { get; init; }
        public IReadOnlyList<Measurement> History { get; init; } = Array.Empty<Measurement>();
    }

    public sealed class Measurement
    {
        public DateTime Timestamp { get; init; }
        public double? WaterLevelCm { get; init; }
        public double? FlowM3s { get; init; }
        public string? Trend { get; init; } // up/down/steady
    }
}



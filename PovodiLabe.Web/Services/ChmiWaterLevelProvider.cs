using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PovodiLabe.Web.Models;

namespace PovodiLabe.Web.Services
{
    public sealed class ChmiWaterLevelProvider : IWaterLevelProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ChmiWaterLevelProvider> _logger;
        private readonly string? _stationsUrl;

        public ChmiWaterLevelProvider(HttpClient httpClient, ILogger<ChmiWaterLevelProvider> logger, IOptions<WaterSourceOptions> options)
        {
            _httpClient = httpClient;
            _logger = logger;
            _stationsUrl = options.Value.Chmi?.StationsJsonUrl;
        }

        public async Task<IReadOnlyList<Station>> GetStationsAsync(CancellationToken cancellationToken)
        {
            var stations = await FetchStationsInternalAsync(cancellationToken);
            return stations;
        }

        public async Task<Station?> GetStationAsync(string stationId, CancellationToken cancellationToken)
        {
            var stations = await FetchStationsInternalAsync(cancellationToken);
            return stations.FirstOrDefault(s => string.Equals(s.Id, stationId, StringComparison.OrdinalIgnoreCase));
        }

        private async Task<IReadOnlyList<Station>> FetchStationsInternalAsync(CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_stationsUrl))
            {
                _logger.LogWarning("CHMI stations URL is not configured.");
                return Array.Empty<Station>();
            }

            try
            {
                using var stream = await _httpClient.GetStreamAsync(_stationsUrl, cancellationToken);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var root = doc.RootElement;

                // Attempt to handle two common shapes: array of stations OR object with a property that holds stations
                var stationElements = root.ValueKind == JsonValueKind.Array
                    ? root.EnumerateArray()
                    : root.EnumerateObject().FirstOrDefault(p => p.Value.ValueKind == JsonValueKind.Array).Value.EnumerateArray();

                var list = new List<Station>();
                foreach (var el in stationElements)
                {
                    var id = GetString(el, "id") ?? GetString(el, "station_id") ?? GetString(el, "code") ?? string.Empty;
                    var name = GetString(el, "name") ?? GetString(el, "station") ?? string.Empty;
                    var river = GetString(el, "river") ?? GetString(el, "river_name") ?? "Labe";
                    var basin = GetString(el, "basin") ?? "Labe";
                    var lat = GetDouble(el, "lat") ?? GetDouble(el, "latitude");
                    var lon = GetDouble(el, "lon") ?? GetDouble(el, "lng") ?? GetDouble(el, "longitude");

                    var level = GetDouble(el, "level") ?? GetDouble(el, "hladina") ?? GetDouble(el, "water_level_cm");
                    var flow = GetDouble(el, "flow") ?? GetDouble(el, "prutok") ?? GetDouble(el, "flow_m3s");
                    var trend = GetString(el, "trend");
                    var ts = GetDateTime(el, "time") ?? GetDateTime(el, "timestamp") ?? DateTime.UtcNow;

                    list.Add(new Station
                    {
                        Id = string.IsNullOrWhiteSpace(id) ? name : id,
                        Name = name,
                        River = river,
                        Basin = basin,
                        Latitude = lat,
                        Longitude = lon,
                        LatestMeasurement = new Measurement
                        {
                            Timestamp = ts,
                            WaterLevelCm = level,
                            FlowM3s = flow,
                            Trend = trend
                        }
                    });
                }

                // Filter only Labe basin if the source includes multiple basins
                var filtered = list.Where(s => (s.Basin?.Contains("labe", StringComparison.OrdinalIgnoreCase) ?? false) || s.River.Equals("Labe", StringComparison.OrdinalIgnoreCase)).ToList();
                return filtered.Count > 0 ? filtered : list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch or parse CHMI stations from {Url}", _stationsUrl);
                return Array.Empty<Station>();
            }
        }

        private static string? GetString(JsonElement el, string name) => el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        private static double? GetDouble(JsonElement el, string name) => el.TryGetProperty(name, out var v) && v.ValueKind is JsonValueKind.Number ? v.GetDouble() : (v.ValueKind == JsonValueKind.String && double.TryParse(v.GetString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : null);
        private static DateTime? GetDateTime(JsonElement el, string name) => el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String && DateTime.TryParse(v.GetString(), out var dt) ? dt : null;
    }

    public sealed class WaterSourceOptions
    {
        public ChmiOptions? Chmi { get; set; }

        public sealed class ChmiOptions
        {
            public string? StationsJsonUrl { get; set; }
        }
    }
}



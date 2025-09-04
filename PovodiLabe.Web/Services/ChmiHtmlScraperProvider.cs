using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using PovodiLabe.Web.Models;

namespace PovodiLabe.Web.Services
{
    public sealed class ChmiHtmlScraperProvider : IWaterLevelProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ChmiHtmlScraperProvider> _logger;
        private readonly Uri _listUri = new("https://hydro.chmi.cz/hpps/popup_hpps_prfdyn_v1.php?N=1&R=11"); // R=11 Labe

        public ChmiHtmlScraperProvider(HttpClient httpClient, ILogger<ChmiHtmlScraperProvider> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IReadOnlyList<Station>> GetStationsAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var resp = await _httpClient.GetAsync(_listUri, cancellationToken);
                resp.EnsureSuccessStatusCode();
                var html = await resp.Content.ReadAsStringAsync(cancellationToken);
                return ParseStations(html);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to scrape CHMI HTML");
                return Array.Empty<Station>();
            }
        }

        public async Task<Station?> GetStationAsync(string stationId, CancellationToken cancellationToken)
        {
            var all = await GetStationsAsync(cancellationToken);
            return all.FirstOrDefault(s => string.Equals(s.Id, stationId, StringComparison.OrdinalIgnoreCase));
        }

        private static IReadOnlyList<Station> ParseStations(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var rows = doc.DocumentNode.SelectNodes("//table//tr") ?? new HtmlNodeCollection(null);
            var list = new List<Station>();
            foreach (var row in rows.Skip(1))
            {
                var cells = row.Elements("td").ToList();
                if (cells.Count < 5) continue;

                // Heuristic mapping based on HPPS popup table: Station, River, Level, Flow, Time
                var name = cells[0].InnerText.Trim();
                var river = cells[1].InnerText.Trim();
                var levelStr = cells[2].InnerText.Trim().Replace("\u00A0", " ");
                var flowStr = cells[3].InnerText.Trim().Replace("\u00A0", " ");
                var timeStr = cells[4].InnerText.Trim();

                double? level = TryParseDouble(levelStr);
                double? flow = TryParseDouble(flowStr);
                DateTime ts = DateTime.UtcNow;
                DateTime.TryParse(timeStr, out ts);

                var id = name.ToUpperInvariant().Replace(' ', '-');

                list.Add(new Station
                {
                    Id = id,
                    Name = name,
                    River = string.IsNullOrWhiteSpace(river) ? "Labe" : river,
                    Basin = "Labe",
                    LatestMeasurement = new Measurement
                    {
                        Timestamp = ts,
                        WaterLevelCm = level,
                        FlowM3s = flow,
                        Trend = null
                    }
                });
            }

            return list;
        }

        private static double? TryParseDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            input = input.Replace(" m3/s", "").Replace(" cm", "").Replace(',', '.');
            return double.TryParse(input, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : null;
        }
    }
}



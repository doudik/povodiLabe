using PovodiLabe.Web.Models;

namespace PovodiLabe.Web.Services
{
    public sealed class MockWaterLevelProvider : IWaterLevelProvider
    {
        private static IReadOnlyList<Station> _stations = new List<Station>
        {
            new Station
            {
                Id = "LABE-USTI",
                Name = "Ústí nad Labem",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.659,
                Longitude = 14.041,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-10),
                    WaterLevelCm = 235,
                    FlowM3s = 380.2,
                    Trend = "steady"
                }
            },
            new Station
            {
                Id = "LABE-HRADEC",
                Name = "Hradec Králové",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.210,
                Longitude = 15.832,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-7),
                    WaterLevelCm = 152,
                    FlowM3s = 52.7,
                    Trend = "up"
                }
            },
            new Station
            {
                Id = "LABE-PARDUBICE",
                Name = "Pardubice",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.034,
                Longitude = 15.781,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-5),
                    WaterLevelCm = 168,
                    FlowM3s = 66.3,
                    Trend = "up"
                }
            },
            new Station
            {
                Id = "LABE-KOLIN",
                Name = "Kolín",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.028,
                Longitude = 15.201,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-9),
                    WaterLevelCm = 140,
                    FlowM3s = 58.1,
                    Trend = "steady"
                }
            },
            new Station
            {
                Id = "LABE-NYMBURK",
                Name = "Nymburk",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.186,
                Longitude = 15.042,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-6),
                    WaterLevelCm = 132,
                    FlowM3s = 61.9,
                    Trend = "down"
                }
            },
            new Station
            {
                Id = "LABE-PODEBRADY",
                Name = "Poděbrady",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.143,
                Longitude = 15.122,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-12),
                    WaterLevelCm = 129,
                    FlowM3s = 60.4,
                    Trend = "down"
                }
            },
            new Station
            {
                Id = "LABE-BRANDYS",
                Name = "Brandýs nad Labem",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.187,
                Longitude = 14.663,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-8),
                    WaterLevelCm = 156,
                    FlowM3s = 88.2,
                    Trend = "steady"
                }
            },
            new Station
            {
                Id = "LABE-KOSTELEC",
                Name = "Kostelec nad Labem",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.221,
                Longitude = 14.585,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-11),
                    WaterLevelCm = 149,
                    FlowM3s = 85.9,
                    Trend = "steady"
                }
            },
            new Station
            {
                Id = "LABE-MELNIK",
                Name = "Mělník",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.353,
                Longitude = 14.474,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-4),
                    WaterLevelCm = 210,
                    FlowM3s = 320.5,
                    Trend = "up"
                }
            },
            new Station
            {
                Id = "LABE-LITOMERICE",
                Name = "Litoměřice",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.534,
                Longitude = 14.131,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-13),
                    WaterLevelCm = 228,
                    FlowM3s = 350.1,
                    Trend = "up"
                }
            },
            new Station
            {
                Id = "LABE-DECIN",
                Name = "Děčín",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.772,
                Longitude = 14.212,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-3),
                    WaterLevelCm = 245,
                    FlowM3s = 410.7,
                    Trend = "steady"
                }
            },
            new Station
            {
                Id = "LABE-VRCHLABI",
                Name = "Vrchlabí",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.626,
                Longitude = 15.610,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-14),
                    WaterLevelCm = 96,
                    FlowM3s = 11.2,
                    Trend = "down"
                }
            },
            new Station
            {
                Id = "LABE-SPINDL",
                Name = "Špindlerův Mlýn",
                River = "Labe",
                Basin = "Labe",
                Latitude = 50.725,
                Longitude = 15.607,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-16),
                    WaterLevelCm = 82,
                    FlowM3s = 7.6,
                    Trend = "steady"
                }
            },
            // Major tributaries for richer demo
            new Station
            {
                Id = "OHRE-LITVINOV",
                Name = "Ohře – Litvínov",
                River = "Ohře",
                Basin = "Labe",
                Latitude = 50.604,
                Longitude = 13.611,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-9),
                    WaterLevelCm = 128,
                    FlowM3s = 35.4,
                    Trend = "up"
                }
            },
            new Station
            {
                Id = "JIZERA-MSENO",
                Name = "Jizera – Mšeno",
                River = "Jizera",
                Basin = "Labe",
                Latitude = 50.726,
                Longitude = 15.167,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-7),
                    WaterLevelCm = 104,
                    FlowM3s = 22.8,
                    Trend = "down"
                }
            },
            new Station
            {
                Id = "CHRUDIMKA-PARDUBICE",
                Name = "Chrudimka – Pardubice",
                River = "Chrudimka",
                Basin = "Labe",
                Latitude = 50.021,
                Longitude = 15.776,
                LatestMeasurement = new Measurement
                {
                    Timestamp = DateTime.UtcNow.AddMinutes(-6),
                    WaterLevelCm = 90,
                    FlowM3s = 8.9,
                    Trend = "steady"
                }
            }
        };

        public Task<IReadOnlyList<Station>> GetStationsAsync(CancellationToken cancellationToken)
        {
            EnsureHistory();
            return Task.FromResult(_stations);
        }

        public Task<Station?> GetStationAsync(string stationId, CancellationToken cancellationToken)
        {
            EnsureHistory();
            var station = _stations.FirstOrDefault(s => string.Equals(s.Id, stationId, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(station);
        }

        private static void EnsureHistory()
        {
            // Generate simple dummy history if not yet present
            if (_stations.Count == 0) return;
            var updated = new List<Station>(_stations.Count);
            foreach (var s in _stations)
            {
                if (s.History != null && s.History.Count > 0)
                {
                    updated.Add(s);
                    continue;
                }

                var baseLevel = s.LatestMeasurement?.WaterLevelCm ?? 150;
                var baseFlow = s.LatestMeasurement?.FlowM3s ?? 50;
                var now = DateTime.UtcNow;
                var rnd = new Random(HashCode.Combine(s.Id));

                var list = new List<Measurement>();
                var points = 48; // last 48 hours, hourly points
                double currentLevel = baseLevel;
                double currentFlow = baseFlow;
                for (int i = points - 1; i >= 0; i--)
                {
                    var ts = now.AddHours(-i);
                    // smooth random walk
                    currentLevel += rnd.NextDouble() * 4 - 2; // -2..+2 cm
                    currentFlow += rnd.NextDouble() * 1.2 - 0.6; // -0.6..+0.6 m3/s
                    list.Add(new Measurement
                    {
                        Timestamp = ts,
                        WaterLevelCm = Math.Max(0, Math.Round(currentLevel, 1)),
                        FlowM3s = Math.Max(0, Math.Round(currentFlow, 2)),
                        Trend = null
                    });
                }

                var latest = list.LastOrDefault();
                var prev = list.Count > 1 ? list[^2] : null;
                var trend = "steady";
                if (latest != null && prev != null && latest.WaterLevelCm.HasValue && prev.WaterLevelCm.HasValue)
                {
                    var diff = latest.WaterLevelCm.Value - prev.WaterLevelCm.Value;
                    trend = diff > 0.5 ? "up" : (diff < -0.5 ? "down" : "steady");
                }

                var withHistory = new Station
                {
                    Id = s.Id,
                    Name = s.Name,
                    River = s.River,
                    Basin = s.Basin,
                    Latitude = s.Latitude,
                    Longitude = s.Longitude,
                    LatestMeasurement = latest == null ? s.LatestMeasurement : new Measurement
                    {
                        Timestamp = latest.Timestamp,
                        WaterLevelCm = latest.WaterLevelCm,
                        FlowM3s = latest.FlowM3s,
                        Trend = trend
                    },
                    History = list
                };

                updated.Add(withHistory);
            }

            _stations = updated;
        }
    }
}



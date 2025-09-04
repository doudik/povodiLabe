using Microsoft.AspNetCore.Mvc;
using PovodiLabe.Web.Services;

namespace PovodiLabe.Web.Controllers
{
    public sealed class StationsController : Controller
    {
        private readonly IWaterLevelProvider _provider;

        public StationsController(IWaterLevelProvider provider)
        {
            _provider = provider;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var stations = await _provider.GetStationsAsync(cancellationToken);
            return View(stations);
        }

        public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction(nameof(Index));
            }

            var station = await _provider.GetStationAsync(id, cancellationToken);
            if (station == null) return NotFound();
            return View(station);
        }

        [HttpGet]
        public async Task<IActionResult> Feed(CancellationToken cancellationToken)
        {
            var stations = await _provider.GetStationsAsync(cancellationToken);

            var payload = stations.Select(s => new
            {
                id = s.Id,
                name = s.Name,
                river = s.River,
                basin = s.Basin,
                lat = s.Latitude,
                lon = s.Longitude,
                level_cm = s.LatestMeasurement?.WaterLevelCm,
                flow_m3s = s.LatestMeasurement?.FlowM3s,
                trend = s.LatestMeasurement?.Trend,
                timestamp = s.LatestMeasurement?.Timestamp,
                history = s.History?.Select(h => new {
                    timestamp = h.Timestamp,
                    level_cm = h.WaterLevelCm,
                    flow_m3s = h.FlowM3s
                })
            });

            return Json(payload);
        }
    }
}



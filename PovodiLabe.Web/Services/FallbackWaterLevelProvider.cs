using Microsoft.Extensions.Logging;
using PovodiLabe.Web.Models;

namespace PovodiLabe.Web.Services
{
	/// <summary>
	/// Tries multiple providers in order and returns the first non-empty result.
	/// Guarantees that callers get some data if any underlying provider can provide it.
	/// </summary>
	public sealed class FallbackWaterLevelProvider : IWaterLevelProvider
	{
		private readonly IReadOnlyList<IWaterLevelProvider> _providers;
		private readonly ILogger<FallbackWaterLevelProvider> _logger;

		public FallbackWaterLevelProvider(IEnumerable<IWaterLevelProvider> providers, ILogger<FallbackWaterLevelProvider> logger)
		{
			_providers = providers.ToList();
			_logger = logger;
		}

		public async Task<IReadOnlyList<Station>> GetStationsAsync(CancellationToken cancellationToken)
		{
			foreach (var provider in _providers)
			{
				try
				{
					var result = await provider.GetStationsAsync(cancellationToken);
					if (result != null && result.Count > 0)
					{
						return result;
					}
				}
				catch (Exception ex)
				{
					_logger.LogWarning(ex, "Provider {Provider} failed in GetStationsAsync, trying next.", provider.GetType().Name);
				}
			}

			_logger.LogInformation("All providers returned empty results. Returning empty list.");
			return Array.Empty<Station>();
		}

		public async Task<Station?> GetStationAsync(string stationId, CancellationToken cancellationToken)
		{
			foreach (var provider in _providers)
			{
				try
				{
					var station = await provider.GetStationAsync(stationId, cancellationToken);
					if (station != null)
					{
						return station;
					}
				}
				catch (Exception ex)
				{
					_logger.LogWarning(ex, "Provider {Provider} failed in GetStationAsync, trying next.", provider.GetType().Name);
				}
			}

			return null;
		}
	}
}



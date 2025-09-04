using PovodiLabe.Web.Models;

namespace PovodiLabe.Web.Services
{
    public interface IWaterLevelProvider
    {
        Task<IReadOnlyList<Station>> GetStationsAsync(CancellationToken cancellationToken);
        Task<Station?> GetStationAsync(string stationId, CancellationToken cancellationToken);
    }
}



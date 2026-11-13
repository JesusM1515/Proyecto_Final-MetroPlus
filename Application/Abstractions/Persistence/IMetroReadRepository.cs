using Application.Features.MetroLines.DTOs;
using Application.Features.Stations.DTOs;

namespace Application.Abstractions.Persistence
{
    public interface IMetroReadRepository
    {
        Task<IReadOnlyList<StationDTO>> GetActiveStationsAsync(
            CancellationToken cancellationToken);

        Task<IReadOnlyList<MetroLineDTO>> GetActiveMetroLinesAsync(
            CancellationToken cancellationToken);
    }
}

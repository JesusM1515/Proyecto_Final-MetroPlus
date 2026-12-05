using Application.Features.MetroLines.DTOs;
using Application.Features.Routes.RoutePlanner.DTO;
using Application.Features.Stations.DTOs;

namespace Application.Abstractions.Contracts
{
    public interface IMetroReadRepository
    {
        Task<IReadOnlyList<StationDTO>> GetActiveStationsAsync(
            CancellationToken cancellationToken);

        Task<IReadOnlyList<MetroLineDTO>> GetActiveMetroLinesAsync(
            CancellationToken cancellationToken);

        Task<IReadOnlyList<RouteConnectionDTO>> GetRouteConnectionsAsync(
            CancellationToken cancellationToken);
    }
}
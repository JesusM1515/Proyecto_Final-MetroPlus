using Application.Features.Stations.DTOs;
using MediatR;

namespace Application.Features.Stations.Queries
{
    public sealed record GetStationsQuery: IRequest<IReadOnlyList<StationDTO>>;
}

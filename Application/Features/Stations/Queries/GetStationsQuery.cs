using Application.Abstractions.Contracts;
using Application.Features.Stations.DTOs;
using Shared.Results;

namespace Application.Features.Stations.Queries
{
    public sealed record GetStationsQuery: IQuery<Result<IReadOnlyList<StationDTO>>>;
}

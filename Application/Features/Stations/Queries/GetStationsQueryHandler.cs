using Application.Abstractions.Persistence;
using Application.Features.Stations.DTOs;
using MediatR;

namespace Application.Features.Stations.Queries
{
    public sealed class GetStationsQueryHandler(IMetroReadRepository repository): IRequestHandler<GetStationsQuery, IReadOnlyList<StationDTO>>
    {
        public Task<IReadOnlyList<StationDTO>> Handle(
            GetStationsQuery request,
            CancellationToken cancellationToken)
        {
            return repository.GetActiveStationsAsync(cancellationToken);
        }
    }
}

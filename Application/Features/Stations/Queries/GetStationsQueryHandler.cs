using Application.Abstractions.Contracts;
using Application.Features.Stations.DTOs;
using Shared.Results;

namespace Application.Features.Stations.Queries
{
    public sealed class GetStationsQueryHandler : IQueryHandler<GetStationsQuery, Result<IReadOnlyList<StationDTO>>>
    {
        private readonly IMetroReadRepository _Metrorepository;

        public GetStationsQueryHandler(IMetroReadRepository Metrorepository)
        {
            this._Metrorepository = Metrorepository;
        }

        public async Task<Result<IReadOnlyList<StationDTO>>> Handle(GetStationsQuery query, CancellationToken cancellationToken = default)
        {
            var Stations = await _Metrorepository.GetActiveStationsAsync(cancellationToken);

            return Result<IReadOnlyList<StationDTO>>.Success(Stations);
        } 
    }
}

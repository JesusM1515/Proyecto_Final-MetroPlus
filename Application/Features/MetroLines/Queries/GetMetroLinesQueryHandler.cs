using Application.Abstractions.Contracts;
using Application.Features.MetroLines.DTOs;
using Shared.Results;

namespace Application.Features.MetroLines.Queries
{
    public sealed class GetMetroLinesQueryHandler : IQueryHandler<GetMetroLinesQuery, Result<IReadOnlyList<MetroLineDTO>>>
    {
        private readonly IMetroReadRepository _Metrorepository;

        public GetMetroLinesQueryHandler(IMetroReadRepository Metrorepository)
        {
            this._Metrorepository = Metrorepository;
        }

        public async Task<Result<IReadOnlyList<MetroLineDTO>>> Handle(GetMetroLinesQuery query, CancellationToken cancellationToken = default)
        {
            var MLines = await _Metrorepository.GetActiveMetroLinesAsync(cancellationToken);

            return Result<IReadOnlyList<MetroLineDTO>>.Success(MLines);
        }
    }
}
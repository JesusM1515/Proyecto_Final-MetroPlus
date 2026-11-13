using Application.Abstractions.Persistence;
using Application.Features.MetroLines.DTOs;
using MediatR;

namespace Application.Features.MetroLines.Queries
{
    public sealed class GetMetroLinesQueryHandler(IMetroReadRepository repository)
    : IRequestHandler<GetMetroLinesQuery, IReadOnlyList<MetroLineDTO>>
    {
        public Task<IReadOnlyList<MetroLineDTO>> Handle(
            GetMetroLinesQuery request,
            CancellationToken cancellationToken)
        {
            return repository.GetActiveMetroLinesAsync(cancellationToken);
        }
    }
}
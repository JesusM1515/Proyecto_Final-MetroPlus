using Application.Abstractions.Contracts;
using Application.Features.MetroLines.DTOs;
using Shared.Results;

namespace Application.Features.MetroLines.Queries
{
    public sealed record GetMetroLinesQuery : IQuery<Result<IReadOnlyList<MetroLineDTO>>>;
        
        //IRequest<IReadOnlyList<MetroLineDTO>>;
}

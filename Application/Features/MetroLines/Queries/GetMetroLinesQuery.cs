using Application.Features.MetroLines.DTOs;
using MediatR;

namespace Application.Features.MetroLines.Queries
{
    public sealed record GetMetroLinesQuery: IRequest<IReadOnlyList<MetroLineDTO>>;
}

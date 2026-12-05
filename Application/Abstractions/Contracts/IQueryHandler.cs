using MediatR;

namespace Application.Abstractions.Contracts
{
    public interface IQuery<TResult> : IRequest<TResult> { }
    public interface IQueryHandler<in TQuery, TResult> : IRequestHandler<TQuery, TResult> where TQuery : IQuery<TResult> {}
}

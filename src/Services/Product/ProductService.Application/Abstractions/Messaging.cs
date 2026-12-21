namespace ProductService.Application.Abstractions;

public interface ICommand<TResponse>;
public interface IQuery<TResponse>;

public interface ICommandHandler<TCommand, TResponse> where TCommand : ICommand<TResponse>
{
	Task<TResponse> Handle(TCommand command, CancellationToken ct);
}

public interface IQueryHandler<TQuery, TResponse> where TQuery : IQuery<TResponse>
{
	Task<TResponse> Handle(TQuery query, CancellationToken ct);
}
namespace Reservas.Application.Consultas;

public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> HandleAsync(
        TQuery query,
        CancellationToken cancellationToken);
}
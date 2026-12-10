namespace Reservas.Application.Comandos;

public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> HandleAsync(
        TCommand command,
        CancellationToken cancellationToken);
}


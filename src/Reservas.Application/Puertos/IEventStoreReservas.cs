using Reservas.Domain;

namespace Reservas.Application.Puertos;

public interface IEventStoreReservas
{
    Task<IReadOnlyList<EventoReserva>> ObtenerEventosAsync(
        Guid reservaId,
        CancellationToken cancellationToken);


    Task GuardarEventosAsync(
        Guid reservaId,
        int versionEsperada,
        IReadOnlyCollection<EventoReserva> eventos,
        CancellationToken cancellationToken);
}
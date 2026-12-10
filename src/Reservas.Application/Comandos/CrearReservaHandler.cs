using Reservas.Application.Puertos;
using Reservas.Domain;

namespace Reservas.Application.Comandos;

public sealed class CrearReservaHandler
    : ICommandHandler<CrearReservaCommand, Guid>
{
    private readonly IEventStoreReservas _eventStore;

    public CrearReservaHandler(IEventStoreReservas eventStore)
    {
        _eventStore = eventStore;
    }

    public async Task<Guid> HandleAsync(
        CrearReservaCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var reservaId = Guid.NewGuid();
        var hoy = DateOnly.FromDateTime(DateTime.Now);

        var reserva = Reserva.Crear(
            reservaId,
            command.ClienteId,
            command.ExcursionId,
            command.FechaExcursion,
            command.HotelId,
            command.Noches,
            hoy);

        await _eventStore.GuardarEventosAsync(
            reserva.ReservaId,
            0,
            reserva.EventosPendientes,
            cancellationToken);

        reserva.MarcarEventosComoPersistidos();

        return reserva.ReservaId;
    }
}
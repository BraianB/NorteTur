namespace Reservas.Application.Comandos;

public sealed record CrearReservaCommand(
    Guid ClienteId,
    string ExcursionId,
    DateOnly FechaExcursion,
    string HotelId,
    int Noches);

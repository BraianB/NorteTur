namespace Reservas.Domain;

/// <summary>
/// Hecho inmutable ocurrido dentro del ciclo de vida de una reserva.
/// La versión permite ordenar los eventos de un mismo agregado.
/// </summary>
public abstract record EventoReserva(int Version, DateTimeOffset FechaUtc);

public sealed record ReservaCreada(
    int Version,
    DateTimeOffset FechaUtc,
    Guid ClienteId,
    string ExcursionId,
    DateOnly FechaExcursion,
    string HotelId,
    int Noches)
    : EventoReserva(Version, FechaUtc);

public sealed record PasajeroAgregado(
    int Version,
    DateTimeOffset FechaUtc,
    int Orden,
    string Nombre,
    string Documento)
    : EventoReserva(Version, FechaUtc);

public sealed record ConfirmacionSolicitada(
    int Version,
    DateTimeOffset FechaUtc)
    : EventoReserva(Version, FechaUtc);

public sealed record ReservaConfirmada(
    int Version,
    DateTimeOffset FechaUtc,
    decimal MontoExcursion,
    decimal MontoAlojamiento,
    decimal Descuento,
    decimal Total,
    string CodigoAutorizacion)
    : EventoReserva(Version, FechaUtc);

public sealed record ReservaRechazada(
    int Version,
    DateTimeOffset FechaUtc,
    string Motivo)
    : EventoReserva(Version, FechaUtc);

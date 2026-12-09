namespace Reservas.Domain;


public sealed class Reserva
{
    private readonly List<Pasajero> _pasajeros = [];
    private readonly List<EventoReserva> _eventosPendientes = [];

    private Reserva(Guid reservaId)
    {
        ReservaId = reservaId;
    }

    public Guid ReservaId { get; }
    public Guid ClienteId { get; private set; }
    public string ExcursionId { get; private set; } = string.Empty;
    public DateOnly FechaExcursion { get; private set; }
    public string HotelId { get; private set; } = string.Empty;
    public int Noches { get; private set; }
    public EstadoReserva Estado { get; private set; }
    public IReadOnlyCollection<Pasajero> Pasajeros => _pasajeros.AsReadOnly();
    public int Version { get; private set; }

    public decimal MontoExcursion { get; private set; }
    public decimal MontoAlojamiento { get; private set; }
    public decimal Descuento { get; private set; }
    public decimal Total { get; private set; }
    public string? CodigoAutorizacion { get; private set; }
    public string? MotivoRechazo { get; private set; }

    public IReadOnlyCollection<EventoReserva> EventosPendientes => _eventosPendientes.AsReadOnly();

    public static Reserva Crear(
        Guid reservaId,
        Guid clienteId,
        string excursionId,
        DateOnly fechaExcursion,
        string hotelId,
        int noches,
        DateOnly hoy)
    {
        if (reservaId == Guid.Empty)
            throw new ArgumentException("El identificador de la reserva es obligatorio.", nameof(reservaId));
        if (clienteId == Guid.Empty)
            throw new ArgumentException("El identificador del cliente es obligatorio.", nameof(clienteId));
        if (string.IsNullOrWhiteSpace(excursionId))
            throw new ArgumentException("La excursión es obligatoria.", nameof(excursionId));
        if (string.IsNullOrWhiteSpace(hotelId))
            throw new ArgumentException("El hotel es obligatorio.", nameof(hotelId));
        if (fechaExcursion <= hoy)
            throw new ArgumentException("La fecha de la excursión debe ser posterior a hoy.", nameof(fechaExcursion));
        if (noches is < 1 or > 14)
            throw new ArgumentOutOfRangeException(nameof(noches), "La cantidad de noches debe estar entre 1 y 14.");

        var reserva = new Reserva(reservaId);
        reserva.AplicarNuevoEvento(new ReservaCreada(
            Version: 1,
            FechaUtc: DateTimeOffset.UtcNow,
            ClienteId: clienteId,
            ExcursionId: excursionId.Trim(),
            FechaExcursion: fechaExcursion,
            HotelId: hotelId.Trim(),
            Noches: noches));

        return reserva;
    }

    public void AgregarPasajero(Pasajero pasajero)
    {
        ArgumentNullException.ThrowIfNull(pasajero);

        if (Estado != EstadoReserva.Borrador)
            throw new InvalidOperationException("Solo se pueden agregar pasajeros a una reserva en Borrador.");
        if (_pasajeros.Count >= 8)
            throw new InvalidOperationException("Una reserva admite como máximo 8 pasajeros.");
        if (_pasajeros.Any(actual => string.Equals(
                actual.Documento,
                pasajero.Documento,
                StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("No puede repetirse el documento de un pasajero en la misma reserva.");

        AplicarNuevoEvento(new PasajeroAgregado(
            Version: Version + 1,
            FechaUtc: DateTimeOffset.UtcNow,
            Orden: _pasajeros.Count + 1,
            Nombre: pasajero.Nombre,
            Documento: pasajero.Documento));
    }


    public void SolicitarConfirmacion()
    {
        if (Estado != EstadoReserva.Borrador)
            throw new InvalidOperationException(
                "Solo se puede solicitar la confirmación de una reserva en Borrador.");

        if (_pasajeros.Count is < 1 or > 8)
            throw new InvalidOperationException(
                "La reserva debe tener entre 1 y 8 pasajeros para confirmarse.");

        AplicarNuevoEvento(new ConfirmacionSolicitada(
            Version: Version + 1,
            FechaUtc: DateTimeOffset.UtcNow));
    }


 public void Confirmar(
    ResultadoTotal resultado,
    string codigoAutorizacion)
{
    if (Estado != EstadoReserva.PendienteConfirmacion)
        throw new InvalidOperationException(
            "Solo se puede confirmar una reserva pendiente de confirmación.");

    ArgumentNullException.ThrowIfNull(resultado);

    if (string.IsNullOrWhiteSpace(codigoAutorizacion))
        throw new ArgumentException(
            "El código de autorización es obligatorio.",
            nameof(codigoAutorizacion));

    AplicarNuevoEvento(new ReservaConfirmada(
        Version: Version + 1,
        FechaUtc: DateTimeOffset.UtcNow,
        MontoExcursion: resultado.MontoExcursion,
        MontoAlojamiento: resultado.MontoAlojamiento,
        Descuento: resultado.Descuento,
        Total: resultado.Total,
        CodigoAutorizacion: codigoAutorizacion.Trim()));
}

public void Rechazar(string motivo)
{
    if (Estado != EstadoReserva.PendienteConfirmacion)
        throw new InvalidOperationException(
            "Solo se puede rechazar una reserva pendiente de confirmación.");

    if (string.IsNullOrWhiteSpace(motivo))
        throw new ArgumentException(
            "El motivo del rechazo es obligatorio.",
            nameof(motivo));

    AplicarNuevoEvento(new ReservaRechazada(
        Version: Version + 1,
        FechaUtc: DateTimeOffset.UtcNow,
        Motivo: motivo.Trim()));
}

    public static Reserva Rehidratar(Guid reservaId, IEnumerable<EventoReserva> eventos)
    {
        ArgumentNullException.ThrowIfNull(eventos);

        var reserva = new Reserva(reservaId);
        foreach (var evento in eventos)
            reserva.Aplicar(evento);

        if (reserva.Version == 0)
            throw new InvalidOperationException("No se puede rehidratar una reserva sin eventos.");

        return reserva;
    }

    public void MarcarEventosComoPersistidos() => _eventosPendientes.Clear();

    private void AplicarNuevoEvento(EventoReserva evento)
    {
        Aplicar(evento);
        _eventosPendientes.Add(evento);
    }

    private void Aplicar(EventoReserva evento)
    {
        ArgumentNullException.ThrowIfNull(evento);

        if (evento.Version != Version + 1)
            throw new InvalidOperationException($"Se esperaba la versión {Version + 1}, pero llegó la {evento.Version}.");

        switch (evento)
        {
            case ReservaCreada creada when Version == 0:
                ClienteId = creada.ClienteId;
                ExcursionId = creada.ExcursionId;
                FechaExcursion = creada.FechaExcursion;
                HotelId = creada.HotelId;
                Noches = creada.Noches;
                Estado = EstadoReserva.Borrador;
                break;

            case PasajeroAgregado agregado:
                _pasajeros.Add(new Pasajero(agregado.Nombre, agregado.Documento));
                break;

            case ConfirmacionSolicitada:
                Estado = EstadoReserva.PendienteConfirmacion;
                break;

            case ReservaConfirmada confirmada:
                MontoExcursion = confirmada.MontoExcursion;
                MontoAlojamiento = confirmada.MontoAlojamiento;
                Descuento = confirmada.Descuento;
                Total = confirmada.Total;
                CodigoAutorizacion = confirmada.CodigoAutorizacion;
                Estado = EstadoReserva.Confirmada;
                break;

            case ReservaRechazada rechazada:
                MotivoRechazo = rechazada.Motivo;
                Estado = EstadoReserva.Rechazada;
                break;

            default:
                throw new InvalidOperationException("El evento no corresponde al estado actual de la reserva.");
        }

        Version = evento.Version;



    }
}

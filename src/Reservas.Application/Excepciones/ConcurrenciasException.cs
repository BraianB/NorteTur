namespace Reservas.Application.Excepciones;

public sealed class ConcurrenciaException : Exception
{
    public Guid ReservaId { get; }
    public int VersionEsperada { get; }
    public int VersionActual { get; }

    public ConcurrenciaException(
        Guid reservaId,
        int versionEsperada,
        int versionActual)
        : base(
            $"Conflicto al guardar la reserva {reservaId}. " +
            $"Se esperaba la versión {versionEsperada}, " +
            $"pero la versión actual es {versionActual}.")
    {
        ReservaId = reservaId;
        VersionEsperada = versionEsperada;
        VersionActual = versionActual;
    }
}
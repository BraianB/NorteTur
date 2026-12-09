namespace Reservas.Domain;

/// <summary>
/// Persona incluida en una reserva.
/// </summary>
public sealed record Pasajero
{
    public string Nombre { get; }
    public string Documento { get; }

    public Pasajero(string nombre, string documento)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del pasajero es obligatorio.", nameof(nombre));

        if (string.IsNullOrWhiteSpace(documento))
            throw new ArgumentException("El documento del pasajero es obligatorio.", nameof(documento));

        Nombre = nombre.Trim();
        Documento = documento.Trim();
    }
}

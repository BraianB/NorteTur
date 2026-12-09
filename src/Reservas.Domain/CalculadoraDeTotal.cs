namespace Reservas.Domain;

public sealed record ResultadoTotal(
    decimal MontoExcursion,
    decimal MontoAlojamiento,
    decimal Descuento,
    decimal Total
);

public static class CalculadoraDeTotal
{
    public static ResultadoTotal Calcular(
    decimal montoExcursion,
    decimal montoAlojamiento,
    int cantidadPasajeros)
    {
        if (montoExcursion < 0)
            throw new ArgumentOutOfRangeException(nameof(montoExcursion), "El monto de la excursión no puede ser negativo.");
        if (montoAlojamiento < 0)
            throw new ArgumentOutOfRangeException(nameof(montoAlojamiento), "El monto del alojamiento no puede ser negativo.");
        if (cantidadPasajeros < 1)
            throw new ArgumentOutOfRangeException(nameof(cantidadPasajeros), "La cantidad de pasajeros debe ser al menos 1.");

        var subtotal = montoExcursion + montoAlojamiento;
        var descuento = cantidadPasajeros >= 4 
        ? subtotal * 0.10m 
        : 0m;

        decimal total = subtotal - descuento;

        return new ResultadoTotal(
            montoExcursion,
            montoAlojamiento,
            descuento,
            total);
    }

}
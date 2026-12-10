using System.ComponentModel.DataAnnotations;

namespace Reservas.Api.Models;

public sealed class CrearReservaRequest
{
    public Guid ClienteId { get; init; }

    [Required]
    [StringLength(20)]
    public string ExcursionId { get; init; } = string.Empty;

    public DateOnly FechaExcursion { get; init; }

    [Required]
    [StringLength(20)]
    public string HotelId { get; init; } = string.Empty;

    [Range(1, 14)]
    public int Noches { get; init; }
}
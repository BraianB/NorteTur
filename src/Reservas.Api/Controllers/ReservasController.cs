using Microsoft.AspNetCore.Mvc;
using Reservas.Api.Models;
using Reservas.Application.Comandos;

namespace Reservas.Api.Controllers;

[ApiController]
[Route("api/reservas")]
public sealed class ReservasController : ControllerBase
{
    private readonly ICommandHandler<CrearReservaCommand, Guid> _crearReservaHandler;

    public ReservasController(
        ICommandHandler<CrearReservaCommand, Guid> crearReservaHandler)
    {
        _crearReservaHandler = crearReservaHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearReservaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CrearReservaCommand(
            request.ClienteId,
            request.ExcursionId,
            request.FechaExcursion,
            request.HotelId,
            request.Noches);

        var reservaId = await _crearReservaHandler.HandleAsync(
            command,
            cancellationToken);

        return Created(
            $"/api/reservas/{reservaId}",
            new
            {
                reservaId,
                estado = "Borrador"
            });
    }
}
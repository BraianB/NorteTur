using Reservas.Application.Comandos;
using Reservas.Infrastructure.Configuracion;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString =
    builder.Configuration.GetConnectionString("NorteTur")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión ConnectionStrings:NorteTur.");

builder.Services.AddReservasInfrastructure(connectionString);

builder.Services.AddScoped<
    ICommandHandler<CrearReservaCommand, Guid>,
    CrearReservaHandler>();

var app = builder.Build();

app.MapControllers();

app.Run();
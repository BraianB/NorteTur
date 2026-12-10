using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Reservas.Application.Puertos;
using Reservas.Infrastructure.EventSourcing;

namespace Reservas.Infrastructure.Configuracion;

public static class ReservasInfrastructureExtensions
{
    public static IServiceCollection AddReservasInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddSingleton<NpgsqlDataSource>(
            _ => NpgsqlDataSource.Create(connectionString));

        services.AddScoped<IEventStoreReservas, PostgresEventStore>();

        return services;
    }
}
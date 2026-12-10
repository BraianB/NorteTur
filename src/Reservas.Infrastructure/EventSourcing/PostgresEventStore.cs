using System.Text.Json;
using Npgsql;
using NpgsqlTypes;
using Reservas.Application.Excepciones;
using Reservas.Application.Puertos;
using Reservas.Domain;

namespace Reservas.Infrastructure.EventSourcing;

public sealed class PostgresEventStore : IEventStoreReservas
{
    private readonly NpgsqlDataSource _dataSource;

    public PostgresEventStore(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<IReadOnlyList<EventoReserva>> ObtenerEventosAsync(
        Guid reservaId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT tipo_evento, datos
            FROM reservas.eventos
            WHERE stream_id = $1
            ORDER BY version;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync(cancellationToken);

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add(new NpgsqlParameter { Value = reservaId });

        var eventos = new List<EventoReserva>();

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var tipoEvento = reader.GetString(0);
            var datos = reader.GetString(1);

            eventos.Add(DeserializarEvento(tipoEvento, datos));
        }

        return eventos;
    }

    public async Task GuardarEventosAsync(
        Guid reservaId,
        int versionEsperada,
        IReadOnlyCollection<EventoReserva> eventos,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventos);

        if (eventos.Count == 0)
            return;

        await using var connection =
            await _dataSource.OpenConnectionAsync(cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(cancellationToken);

        var versionActual = await ObtenerVersionActualAsync(
            connection,
            transaction,
            reservaId,
            cancellationToken);

        if (versionActual != versionEsperada)
        {
            throw new ConcurrenciaException(
                reservaId,
                versionEsperada,
                versionActual);
        }

        const string sql = """
            INSERT INTO reservas.eventos
                (stream_id, version, tipo_evento, datos, fecha_utc)
            VALUES
                ($1, $2, $3, $4, $5);
            """;

        var ultimaVersion = versionEsperada;

        try
        {
            foreach (var evento in eventos)
            {
                if (evento.Version != ultimaVersion + 1)
                {
                    throw new InvalidOperationException(
                        $"Se esperaba el evento versión {ultimaVersion + 1}, " +
                        $"pero llegó la versión {evento.Version}.");
                }

                await using var command =
                    new NpgsqlCommand(sql, connection, transaction);

                command.Parameters.Add(new NpgsqlParameter { Value = reservaId });
                command.Parameters.Add(new NpgsqlParameter { Value = evento.Version });
                command.Parameters.Add(new NpgsqlParameter
                {
                    Value = evento.GetType().Name
                });
                command.Parameters.Add(new NpgsqlParameter
                {
                    NpgsqlDbType = NpgsqlDbType.Jsonb,
                    Value = JsonSerializer.Serialize(evento, evento.GetType())
                });
                command.Parameters.Add(new NpgsqlParameter
                {
                    Value = evento.FechaUtc
                });

                await command.ExecuteNonQueryAsync(cancellationToken);
                ultimaVersion = evento.Version;
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch (PostgresException exception)
            when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            await transaction.RollbackAsync(cancellationToken);

            var versionReal = await ObtenerVersionActualAsync(
                connection,
                null,
                reservaId,
                cancellationToken);

            throw new ConcurrenciaException(
                reservaId,
                versionEsperada,
                versionReal);
        }
    }

    private static async Task<int> ObtenerVersionActualAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        Guid reservaId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT COALESCE(MAX(version), 0)
            FROM reservas.eventos
            WHERE stream_id = $1;
            """;

        await using var command =
            new NpgsqlCommand(sql, connection, transaction);

        command.Parameters.Add(new NpgsqlParameter { Value = reservaId });

        var resultado = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(resultado);
    }

    private static EventoReserva DeserializarEvento(
        string tipoEvento,
        string datos)
    {
        return tipoEvento switch
        {
            nameof(ReservaCreada) =>
                Deserializar<ReservaCreada>(datos),

            nameof(PasajeroAgregado) =>
                Deserializar<PasajeroAgregado>(datos),

            nameof(ConfirmacionSolicitada) =>
                Deserializar<ConfirmacionSolicitada>(datos),

            nameof(ReservaConfirmada) =>
                Deserializar<ReservaConfirmada>(datos),

            nameof(ReservaRechazada) =>
                Deserializar<ReservaRechazada>(datos),

            _ => throw new InvalidOperationException(
                $"Tipo de evento desconocido: {tipoEvento}.")
        };
    }

    private static T Deserializar<T>(string datos)
        where T : EventoReserva
    {
        return JsonSerializer.Deserialize<T>(datos)
            ?? throw new InvalidOperationException(
                $"No se pudo deserializar el evento {typeof(T).Name}.");
    }
}
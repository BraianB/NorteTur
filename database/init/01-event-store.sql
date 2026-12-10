CREATE SCHEMA IF NOT EXISTS reservas;

CREATE TABLE IF NOT EXISTS reservas.eventos
(
    id BIGSERIAL PRIMARY KEY,
    stream_id UUID NOT NULL,
    version INT NOT NULL,
    tipo_evento VARCHAR(100) NOT NULL,
    datos JSONB NOT NULL,
    fecha_utc TIMESTAMPTZ NOT NULL,

    CONSTRAINT uq_eventos_stream_version
        UNIQUE (stream_id, version)
);
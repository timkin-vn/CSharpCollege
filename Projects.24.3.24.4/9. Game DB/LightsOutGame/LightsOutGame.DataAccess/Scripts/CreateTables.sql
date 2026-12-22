-- Таблицы игры Lights Out (ADO.NET). Скрипт можно выполнять повторно.
CREATE TABLE IF NOT EXISTS players
(
    id          serial PRIMARY KEY,
    name        varchar(50) NOT NULL UNIQUE,
    created_at  timestamp with time zone NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS games
(
    id               serial PRIMARY KEY,
    player_id        integer NOT NULL REFERENCES players (id) ON DELETE CASCADE,
    size             integer NOT NULL CHECK (size BETWEEN 4 AND 7),
    difficulty       integer NOT NULL,
    lights           varchar(49) NOT NULL,
    history          text NOT NULL DEFAULT '',
    move_count       integer NOT NULL DEFAULT 0,
    elapsed_seconds  integer NOT NULL DEFAULT 0,
    is_won           boolean NOT NULL DEFAULT false,
    created_at       timestamp with time zone NOT NULL DEFAULT now(),
    updated_at       timestamp with time zone NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_games_player_id ON games (player_id);

-- Creates only the configured primary database if absent, then bootstraps its schema.
-- Requires psql; run while connected to the maintenance database "postgres".
\set ON_ERROR_STOP on

SELECT format('CREATE DATABASE %I OWNER %I ENCODING %L',
              'FifteenGame.2.Dev.24.3.24.4', 'postgres', 'UTF8')
WHERE NOT EXISTS (
    SELECT 1 FROM pg_database WHERE datname = 'FifteenGame.2.Dev.24.3.24.4'
)
\gexec

\connect "FifteenGame.2.Dev.24.3.24.4"
\ir create_database_schema.sql
\ir seed_data.sql

\echo 'PostgreSQL setup complete for FifteenGame.2.Dev.24.3.24.4'

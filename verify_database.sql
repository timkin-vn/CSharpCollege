\set ON_ERROR_STOP on
\echo '--- Entity tables ---'
SELECT table_schema, table_name
  FROM information_schema.tables
 WHERE table_schema='public' AND table_type='BASE TABLE'
   AND table_name IN ('Users','Games','Cells','__MigrationHistory')
 ORDER BY table_name;

\echo '--- Entity columns / nullability ---'
SELECT table_name, column_name, data_type, is_nullable, column_default
  FROM information_schema.columns
 WHERE table_schema='public' AND table_name IN ('Users','Games','Cells')
 ORDER BY table_name, ordinal_position;

\echo '--- Foreign keys ---'
SELECT conrelid::regclass AS table_name, conname, pg_get_constraintdef(oid) AS definition
  FROM pg_constraint
 WHERE contype='f' AND connamespace='public'::regnamespace
 ORDER BY conrelid::regclass::text, conname;

\echo '--- Indexes ---'
SELECT tablename, indexname, indexdef
  FROM pg_indexes
 WHERE schemaname='public' AND tablename IN ('Users','Games','Cells')
 ORDER BY tablename, indexname;

\echo '--- EF6 migrations ---'
SELECT "MigrationId", "ContextKey", "ProductVersion"
  FROM public."__MigrationHistory"
 ORDER BY "MigrationId";

\echo '--- Seed record ---'
SELECT "Id", "Name", "WinStreak" FROM public."Users" WHERE "Id"=1;

-- EF6 Configuration.Seed() contains only this Admin record.
-- ON CONFLICT DO NOTHING preserves any existing user's name or state.
\set ON_ERROR_STOP on

INSERT INTO public."Users" ("Id", "Name", "WinStreak")
VALUES (1, 'Admin', 0)
ON CONFLICT ("Id") DO NOTHING;

-- Synchronize every owned serial sequence with current rows, including explicit historical IDs.
SELECT setval(
    pg_get_serial_sequence('public."Users"', 'Id'),
    GREATEST(COALESCE((SELECT MAX("Id") FROM public."Users"), 1), 1),
    EXISTS (SELECT 1 FROM public."Users")
);
SELECT setval(
    pg_get_serial_sequence('public."Games"', 'Id'),
    GREATEST(COALESCE((SELECT MAX("Id") FROM public."Games"), 1), 1),
    EXISTS (SELECT 1 FROM public."Games")
);
SELECT setval(
    pg_get_serial_sequence('public."Cells"', 'Id'),
    GREATEST(COALESCE((SELECT MAX("Id") FROM public."Cells"), 1), 1),
    EXISTS (SELECT 1 FROM public."Cells")
);

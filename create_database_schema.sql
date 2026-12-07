-- FifteenGame PostgreSQL schema (derived from EF6 migrations in project 9).
-- Safe to re-run on an empty DB or on an already matching final schema.
-- It deliberately stops on a pre-FixModel/partially incompatible schema instead of
-- dropping/renaming data-bearing columns such as Cells.Value or Games.MoveCount.
\set ON_ERROR_STOP on

BEGIN;
CREATE SCHEMA IF NOT EXISTS public;

CREATE TABLE IF NOT EXISTS public."Users" (
    "Id"        SERIAL NOT NULL,
    "Name"      text,
    "WinStreak" integer NOT NULL DEFAULT 0,
    CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS public."Games" (
    "Id"          SERIAL NOT NULL,
    "UserId"      integer NOT NULL,
    "Money"       integer NOT NULL,
    "TurnsPlayed" integer NOT NULL,
    CONSTRAINT "PK_Games" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS public."Cells" (
    "Id"          SERIAL NOT NULL,
    "GameId"      integer NOT NULL,
    "Row"         integer NOT NULL,
    "Column"      integer NOT NULL,
    "PeopleCount" integer NOT NULL,
    "HasShop"     boolean NOT NULL,
    "IsVeggie"    boolean NOT NULL,
    "IsRevealed"  boolean NOT NULL,
    CONSTRAINT "PK_Cells" PRIMARY KEY ("Id")
);

-- Do not bless a partial/old schema with completed EF migration history.
DO $$
DECLARE
    missing text;
    mismatched text;
BEGIN
    SELECT string_agg(expected.table_name || '.' || expected.column_name, ', ')
      INTO missing
      FROM (VALUES
        ('Users','Id'), ('Users','Name'), ('Users','WinStreak'),
        ('Games','Id'), ('Games','UserId'), ('Games','Money'), ('Games','TurnsPlayed'),
        ('Cells','Id'), ('Cells','GameId'), ('Cells','Row'), ('Cells','Column'),
        ('Cells','PeopleCount'), ('Cells','HasShop'), ('Cells','IsVeggie'), ('Cells','IsRevealed')
      ) AS expected(table_name, column_name)
      LEFT JOIN information_schema.columns c
        ON c.table_schema = 'public'
       AND c.table_name = expected.table_name
       AND c.column_name = expected.column_name
     WHERE c.column_name IS NULL;

    IF missing IS NOT NULL THEN
        RAISE EXCEPTION 'The existing FifteenGame schema is incomplete. Missing columns: %. Do not seed EF migration history; apply the original EF6 migrations first.', missing;
    END IF;

    SELECT string_agg(expected.table_name || '.' || expected.column_name, ', ')
      INTO mismatched
      FROM (VALUES
        ('Users','Id','integer','NO'), ('Users','Name','text','YES'), ('Users','WinStreak','integer','NO'),
        ('Games','Id','integer','NO'), ('Games','UserId','integer','NO'), ('Games','Money','integer','NO'), ('Games','TurnsPlayed','integer','NO'),
        ('Cells','Id','integer','NO'), ('Cells','GameId','integer','NO'), ('Cells','Row','integer','NO'), ('Cells','Column','integer','NO'),
        ('Cells','PeopleCount','integer','NO'), ('Cells','HasShop','boolean','NO'), ('Cells','IsVeggie','boolean','NO'), ('Cells','IsRevealed','boolean','NO')
      ) AS expected(table_name, column_name, data_type, is_nullable)
      JOIN information_schema.columns c
        ON c.table_schema = 'public'
       AND c.table_name = expected.table_name
       AND c.column_name = expected.column_name
     WHERE c.data_type <> expected.data_type
        OR c.is_nullable <> expected.is_nullable;

    IF mismatched IS NOT NULL THEN
        RAISE EXCEPTION 'The existing FifteenGame schema has incompatible column types/nullability: %. Do not seed EF migration history.', mismatched;
    END IF;

    IF pg_get_serial_sequence('public."Users"', 'Id') IS NULL
       OR pg_get_serial_sequence('public."Games"', 'Id') IS NULL
       OR pg_get_serial_sequence('public."Cells"', 'Id') IS NULL THEN
        RAISE EXCEPTION 'One or more Id columns do not have PostgreSQL identity/serial sequences. Do not seed EF migration history.';
    END IF;

    IF EXISTS (
        SELECT 1
          FROM (VALUES ('Users'::text), ('Games'::text), ('Cells'::text)) t(table_name)
         WHERE NOT EXISTS (
            SELECT 1
              FROM pg_constraint p
              JOIN pg_attribute a
                ON a.attrelid = p.conrelid AND a.attname = 'Id' AND NOT a.attisdropped
             WHERE p.conrelid = format('public.%I', t.table_name)::regclass
               AND p.contype = 'p'
               AND p.conkey = ARRAY[a.attnum]::smallint[]
         )
         AND EXISTS (
            SELECT 1 FROM pg_constraint p2
             WHERE p2.conrelid = format('public.%I', t.table_name)::regclass
               AND p2.contype = 'p'
         )
    ) THEN
        RAISE EXCEPTION 'Primary keys must be on the Id column for Users, Games and Cells. Refusing to seed EF migration history.';
    END IF;

    IF EXISTS (
        SELECT 1 FROM information_schema.columns
         WHERE table_schema='public' AND table_name='Cells' AND column_name='Value'
    ) OR EXISTS (
        SELECT 1 FROM information_schema.columns
         WHERE table_schema='public' AND table_name='Games' AND column_name='MoveCount'
    ) THEN
        RAISE EXCEPTION 'Detected pre-FixModel columns (Cells.Value and/or Games.MoveCount). The SQL bootstrap will not drop or reinterpret existing data. Apply EF6 migrations to this database instead.';
    END IF;
END $$;

-- Ensure PKs exist when a matching table was created manually before this script.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid='public."Users"'::regclass AND contype='p') THEN
        ALTER TABLE public."Users" ADD CONSTRAINT "PK_Users" PRIMARY KEY ("Id");
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid='public."Games"'::regclass AND contype='p') THEN
        ALTER TABLE public."Games" ADD CONSTRAINT "PK_Games" PRIMARY KEY ("Id");
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid='public."Cells"'::regclass AND contype='p') THEN
        ALTER TABLE public."Cells" ADD CONSTRAINT "PK_Cells" PRIMARY KEY ("Id");
    END IF;
END $$;

-- Foreign keys are conditional and enforce the cascade behavior from migration EntitiesLinked.
DO $$
DECLARE
    games_user_att smallint;
    users_id_att smallint;
    cells_game_att smallint;
    games_id_att smallint;
BEGIN
    SELECT attnum INTO games_user_att FROM pg_attribute WHERE attrelid='public."Games"'::regclass AND attname='UserId' AND NOT attisdropped;
    SELECT attnum INTO users_id_att FROM pg_attribute WHERE attrelid='public."Users"'::regclass AND attname='Id' AND NOT attisdropped;
    SELECT attnum INTO cells_game_att FROM pg_attribute WHERE attrelid='public."Cells"'::regclass AND attname='GameId' AND NOT attisdropped;
    SELECT attnum INTO games_id_att FROM pg_attribute WHERE attrelid='public."Games"'::regclass AND attname='Id' AND NOT attisdropped;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
         WHERE c.conrelid='public."Games"'::regclass AND c.confrelid='public."Users"'::regclass
           AND c.contype='f' AND c.conkey=ARRAY[games_user_att]::smallint[]
           AND c.confkey=ARRAY[users_id_att]::smallint[] AND c.confdeltype='c'
    ) THEN
        ALTER TABLE public."Games" ADD CONSTRAINT "FK_Games_Users_UserId"
            FOREIGN KEY ("UserId") REFERENCES public."Users" ("Id") ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
         WHERE c.conrelid='public."Cells"'::regclass AND c.confrelid='public."Games"'::regclass
           AND c.contype='f' AND c.conkey=ARRAY[cells_game_att]::smallint[]
           AND c.confkey=ARRAY[games_id_att]::smallint[] AND c.confdeltype='c'
    ) THEN
        ALTER TABLE public."Cells" ADD CONSTRAINT "FK_Cells_Games_GameId"
            FOREIGN KEY ("GameId") REFERENCES public."Games" ("Id") ON DELETE CASCADE;
    END IF;
END $$;

-- Indexes created by the original EntitiesLinked migration.
CREATE INDEX IF NOT EXISTS "IX_UserId" ON public."Games" ("UserId");
CREATE INDEX IF NOT EXISTS "IX_GameId" ON public."Cells" ("GameId");

-- EF6 Code First migration history. Model values below are the original compressed
-- Target snapshots embedded in each .resx migration resource; ContextKey is EF6 default.
CREATE TABLE IF NOT EXISTS public."__MigrationHistory" (
    "MigrationId"   character varying(150) NOT NULL,
    "ContextKey"    character varying(300) NOT NULL,
    "Model"         bytea NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___MigrationHistory" PRIMARY KEY ("MigrationId", "ContextKey")
);

INSERT INTO public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion")
VALUES ('202605290623428_Initial', 'FifteenGame.DataAccess.EF.Migrations.Configuration', decode(
    'H4sIAAAAAAAEAM1X227cNhB9L5B/IPjsLL12EbSGlMBdewMjWduInLxzpZFMhCJVkjJ2v60P/aT+Qoe6r2TZjlsUhQFjRc2cmTk8M7P71x9/Bh92uSQPYKzQKqTLxTEloGKdCJWFtHTp21/oh/dvfgouk3xHvrV2p94OPZUN6b1zxRljNr6HnNtFLmKjrU7dItY544lmJ8fHv7LlkgFCUMQiJPhSKidyqB7wcaVVDIUrudzoBKRtzvFNVKGSa56DLXgMIV2L1AGoj3iyuOCOn8cxWLu4XFdPiORg5yg5l4JjchHIlBKulHbcYepnXy1EzmiVRQUecHm3LwDtUi4tNCWd9eYvre74xFfHescWKi6t0/kPAi5PG7rY2P1VpNOOTiT0Eol3e191RWpIkRBDyTjQ2Uoab/QU3xWUALvwEEdk1vCo0w3Ky/8dkVUpXWkgVFA6w+URuS23UsSfYH+nv4MKVSnlMG1MHN8dHODRrdEFGLf/AmlTzFVCCTv0Y2PHzm3gU5d6pdzpCSXXGJxvJXSqGNASOW3gIygw3EFyy50DozwGVLxOoo9i+f9tNJQhNhklG777DCpz9yHFjxR53EHSnjQZfFUCexKdnCnhMEjA+iudXrTvBy4w3SaBwSUdtMvk/vFOGwnYJuphYTV8BG4gI0tJn0vde4taXo8l3KXWdzur270dC2xmLgQbXhTI3WBONCckqofE6m30462S1xgsto90TJdtFwmVwDMYvcXQmOlaGOs8v1vub2+V5BOzmYuYIbkNOuR63A099a21/zy59vmhWd/VCLbndo3l5ijzqnLoUmsmyMStGt5ccvNIu620LHM117JPedcNNPSvT6YIARvlPeaLTQgbDY4x+09peGzSRe+0PNJs0Ojn+YU3EVRtQglS8yASL6brIrO/y/5kw5VIwbp6mNLlu8XJaCP+f7YTszaRL1hR//k2EMr9TMmzA3+yLV6+AerR2wP80+E+HT3Pz+zZkV2rLKRFtZkx5TrHZs6/cqBPRR+w4XfB4AKsyHoI/81QQezF1YO2Nlcq1S27WNQwo9ZkRP4GHE/8+DNOpDx2+NrPwWoNf+OyRJPLfAvJlbopXVG6c2sh38qDtR6wp+NXW+sw5+Cm8E/23ygB0xRYAtyo30ohky7v9VR8cxBeJo2iMSv8GoJw2b5DutbqhUANfRdQgPL9cAd5IRHM3qiIP8BrckN5fYaMx/t2lM2DPH8Rh7QHF4Jnhue2wej9/e8b5n/gvP8bymhI0xINAAA=', 'base64'), '6.5.2')
ON CONFLICT ("MigrationId", "ContextKey") DO NOTHING;

INSERT INTO public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion")
VALUES ('202605290652002_GameTablesAdded', 'FifteenGame.DataAccess.EF.Migrations.Configuration', decode(
    'H4sIAAAAAAAEAO1ZzW7jNhC+F+g7CDxnzTgpijaQd5E68SLo2gni7N5paewIpUhVpFL72XroI/UVOhT1L8uW7aTYFotcoiHn43DmI2eG/vvPv9wP65A7LxCrQIoRGQ7OiQPCk34gViOS6OW7n8iH999/59764dr5ks+7NPNQU6gRedY6uqJUec8QMjUIAy+WSi71wJMhZb6kF+fnP9PhkAJCEMRyHPcxEToIIf3Az7EUHkQ6YXwqfeAqk+PIPEV1ZiwEFTEPRmQSLDWA+IiSwQ3T7NrzQKnB7ST9QiQNa02cax4wNG4OfEkcJoTUTKPpV58VzHUsxWoeoYDxp00EOG/JuIJsS1fl9L67O78wu6OlYg7lJUrL8EDA4WXmLtpUP8rppHAnOvQWHa83ZtepU0dkDJwTp7nQ1ZjHZtIuf6dQAaiBgThzOieeFbxBepm/M2eccJ3EMBKQ6Jih8kOy4IH3K2ye5G8gRiJBoypmo+E4VhOg6CGWEcR68wjLbDN3PnFoXY82FQu1io7d6p3QlxfEmeHibMGhYEXFLXMtY/gIAmKmwX9gWkMsDAakfm2t3ljLOGf/ersxHuUfpwGMJU9CcRrGF8YTOATCpSXzdvLRuOhEPpqxb3zsw0e8DeNT+TiVLzCWeKG/CR2MhSfSwUB8o0MfOszSs2dXwyyJNQBxpmz9CcRKP2Ok2ZqgH9fg55LMgs8iwJIBlXScHBRok65ZgOZmBlSCVMvmrfhjTDMKqGzV+sYs/Bx0Jcsp4pS22NJgYLMf3a1szNmmbK+qPcqGfduULbG3uapwSlkGUVsH5fUS7SiY3CmLIoxapYDKJM7cVk/jd/PDa4jQYlBPbSklCmuLlZCDbAWNUZN2fJgEsdImsgtmeDP2w9a0Dgp0ODlftBrl5jksXZ/PNv+3CNddTVqWNGBL305wuyEesHTnUJiWlVYttbSqZZzFWw66Tc1dl8Uu7byyqCLksv4oaW1RhUgF/fXz0qIKkcv6o2TFRRUkE7UxXNqIQjP6tBX+xgXc5FIvptkr4fWZll4phzNtu9rbMC2vGaoIuaw/SqVqqAJVxF9NrO0N/vqxTjPA4bHervY2sbYFQVV/tiXnvXlsWpmxOaVYvciQjUzoZllp//tCK03ZKcRB17wEvklRs2ilfuelZMpEsASlbXFIhj8OLhoPEF/PYwBVyuc9XgT+9eo2EPoH4uwtYA9sTuoNt13j+H77KP16u30URK3b7oFwWLP9Pwl1vZc9ys+tVvY1fd2+t/+7vq42irZDKwFO7QHbfcL+1q6zs7OX94hEaQOPJlsbs3awR9/X2fZ1IGe9Yo+msLMn7EDOGskjO8Z2/nNp9RXevQEVrEoI8yYvwDN5pgTN59yJpcwZgZuqWpRPaZ4s0Mw3lVCsgyXzNA6bkih9YUhvtxG5DRfg34n7REeJvlYKwgWvvVi4dPf6aVtct9m9j8yXeo0toJkBbgHuxS9JwP3C7smWO6EDwlA7O4Vo1Vyb07jaFEgzKXoCZe67gQiEOcNPEEYcwdS9mLMXOMY2pNcnWDFvk1c13SD7A1F3u3sTsFXMQpVhlPrmlyVqflp6/w+65tvujBoAAA==', 'base64'), '6.5.2')
ON CONFLICT ("MigrationId", "ContextKey") DO NOTHING;

INSERT INTO public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion")
VALUES ('202605290656113_EntitiesLinked', 'FifteenGame.DataAccess.EF.Migrations.Configuration', decode(
    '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', 'base64'), '6.5.2')
ON CONFLICT ("MigrationId", "ContextKey") DO NOTHING;

INSERT INTO public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion")
VALUES ('202606260415584_FixModel', 'FifteenGame.DataAccess.EF.Migrations.Configuration', decode(
    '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', 'base64'), '6.5.2')
ON CONFLICT ("MigrationId", "ContextKey") DO NOTHING;

INSERT INTO public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion")
VALUES ('202606261635209_AddWinStreak', 'FifteenGame.DataAccess.EF.Migrations.Configuration', decode(
    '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', 'base64'), '6.5.2')
ON CONFLICT ("MigrationId", "ContextKey") DO NOTHING;

INSERT INTO public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion")
VALUES ('202606261733083_AddWinStreakFinal', 'FifteenGame.DataAccess.EF.Migrations.Configuration', decode(
    'H4sIAAAAAAAEAO1a3W7bNhS+H7B3EHQ5pFbSbkAX2C1SJ+mCNT+I02x3ASMdO0IpUhOpzMawJ9vFHmmvsENRP5Qo2bKduj8oetOQPB8PD79DHn30f//8O3w9j6jzCIkIORu5B4N91wHm8yBks5Gbyumzl+7rV99/NzwJorlzW4x7ocahJRMj90HK+NDzhP8AERGDKPQTLvhUDnweeSTg3vP9/Z+9gwMPEMJFLMcZXqdMhhFkf+CfY858iGVK6DkPgIq8HXsmGapzQSIQMfFh5J6GUwnA3mLL4JhIcuT7IMTg5DT7C5EkzKXrHNGQoHMToFPXIYxxSSS6fvhewEQmnM0mMTYQerOIAcdNCRWQL+mwGt53dfvP1eq8yrCA8lMhebQm4MGLPFxe03yjoLtlODGgJxh4uVCrzoI6csdAqes0Jzoc00QNWhbvDCoEMVAQe07nwL2SN0gv9W/PGadUpgmMGKQyIWh8ld7T0P8VFjf8A7ARS9Epw210HPtqDdh0lfAYErm4hmm+mLPAdby6ndc0LM0MG73UMyZfPHedC5yc3FMoWWGEZSJ5Am+BQUIkBFdESkiYwoAsrtbsjblUcFbPtxzjmv+5HcCY0zRi22FcAY8pjDnm8XZAvxAxeeBxAfKGcwqErQ1zJm5hNgthe5xreARCIVgb6YI8hrOMJS2b7jrXQLNO8RDG+lwaqI47lTzCdU4THl1zmg/XrXc3JJmBCjC3uiY8TfyGE0Ovyu6lOa892irnVd+3nO+T83jjJNvm/DlnsNgO4iZNmLiiZAHr+tJJ7Jy6mzC7oG8LswvS9/VCxbfVCdVxp4BrTlStVnoZXVull/Zoq/RSEN/Sq096XWRnmZ4NKzusW13nnMzfAZvJB8wcMsfdD+cQFC25B+9ZiGUuGskkXZk8v4UMsYF8eKrUyWm5CWubqdNC6D6sPRKC+2E2u+FTnrT1VZywwOnOYB35Iusx+EjEMEbq4aT4ReE2KXbJjoGCBOfI1xXxmAifBHbw0PGghyNlFleO6Jq27sgPFj5yHBJFMkLxs0Fg1oRM2gkRMj+MCe2MQMOiZxKp9ZXYzZ5jiIEp/neuts+kRbFpT1ziNwK+KiJDz2DNcjIZNO7awzZOV3uoD9GdkKntSljO6icikx2BHZDJXm2fSYsqZgdk0ueV+pJHC0hyB4y7sPahb12z6Gl+04r8cG/uu4KfgKxXMdUpWTtEvOXG+UFtGWvSrDBWMW0z1tRvGBvBqk9f1FnGALsKa+7a0iO99LNcn7XrS09iwz73rZmM9cX0WKh5K9oL7TpsVh03hqP5XixZaMspsSpQSxZaXMslzSvNy9OiVyGOeR3q2PCcxDGWO4Zalrc4Ey2VjZ9N1heMIo3h+aJFNyq9LWfC4o3MoNGrNIYATsNESJWr90SVRuMgsoZ1JHVH2hSTmnlr71eRTMVo9X/rCOmWDnXe20diDneKy43UYZqVrQ2m22aZhEkoSVoqZK3DdJ/p3dbFzW4idN323SiZkGRCZA397QsdyYQo2vqj1JQkE6rW0R+vFJRMrLKxP06lKNX2qWxdB6nSlOpYVbuNNvQajLMuXovqVsVTz5teWdV1im6bVdmFuH5WtZt9nKwqShwToavs6UbJpRoTJG/qj1HTakykWsdnwxl9dz49Z7I6aH3OtJt9HM5o9cG0v2ip/JYhGNKCCWM073ifrcqkOaScvaxQGpXIMK8KVj/mWWWCHuI6GKTHMFAlwkU8E3/QquWcsHAKQmpVyz34aXDwsvHc9/k8vXlCBLTH+9vOdTn8FPvRdVZKb2tqzPXnLT2H9X12hh+L85H7V2Zz6Jz9fqfN9pzLBPf30Nl3/t7mUUxPu9Wb2EYQLU9iG+E0XsTuOadbP4dtCNJ8C+sBs94b1FfC+/oTT2/ea7OteF97GNqIbi3vQj1w1nsL+Uq22Xxq0OJTBbDRK8IWgd5Yvv9Uir2W03Yn0u9CSu2QCr5MKf5Tqe+9SPmEgvuuHmy+DFndFupWq+WdYrmu3kdunD0946bqY61dBG6T0juV9A7kdtW1TWfvlNk7kFv14I8qwlty8lI12tyHSn/8bIR2S1tf+YawcvlPI6bbn6aYUsavUTGVRTirINRvUxn4tWQqx5yxKS9yuuFRMaRZr4EkgRI8EhlOiS+xWykf2a8WbglNcchJdA/BGbtMZZxKXDJE97SmHqmzYdn82YtB3efhZZz9zOAploBuhrgEuGRv0pAGpd+nLcVLB4Q6dPK6TO2lVPXZbFEiXWBR2w8oD195Vt5AFFMEE5dsQh5hE9+QrO9gRvxFITh0g6zeiHrYh8chmSUkEjlGZY9/IoeDaP7qf6HwdAeULQAA', 'base64'), '6.5.2')
ON CONFLICT ("MigrationId", "ContextKey") DO NOTHING;

-- Intentionally no destructive DDL. If this succeeds, the schema matches the final EF model.
COMMIT;

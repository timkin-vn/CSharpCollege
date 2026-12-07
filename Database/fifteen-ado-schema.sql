-- Схема БД для проекта "9. Game DB / ADO.NET" (база FifteenGame.1.Dev.<группа>).
-- Таблицы и столбцы совпадают с запросами в FifteenGame.DataAccess/Repositories.
-- Скрипт можно запускать повторно: существующие таблицы и данные не трогаются.

SET client_min_messages = warning;

CREATE TABLE IF NOT EXISTS "Users" (
    "Id"   serial PRIMARY KEY,
    "Name" text   NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_Users_Name" ON "Users" ("Name");

CREATE TABLE IF NOT EXISTS "Games" (
    "Id"        serial  PRIMARY KEY,
    "UserId"    integer NOT NULL REFERENCES "Users" ("Id") ON DELETE CASCADE,
    "MoveCount" integer NOT NULL DEFAULT 0
);

CREATE INDEX IF NOT EXISTS "IX_Games_UserId" ON "Games" ("UserId");

CREATE TABLE IF NOT EXISTS "Cells" (
    "Id"     serial  PRIMARY KEY,
    "GameId" integer NOT NULL REFERENCES "Games" ("Id") ON DELETE CASCADE,
    "Row"    integer NOT NULL,
    "Column" integer NOT NULL,
    "Value"  integer NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_Cells_GameId" ON "Cells" ("GameId");

-- Начальные данные: игрок для входа и пользователи, на которые рассчитаны юнит-тесты
-- (тесты ищут хотя бы одного пользователя с именем TestUser0..TestUser99).
INSERT INTO "Users" ("Name")
SELECT v.name
FROM (VALUES ('Player'), ('TestUser1'), ('TestUser2')) AS v(name)
WHERE NOT EXISTS (SELECT 1 FROM "Users" u WHERE u."Name" = v.name);

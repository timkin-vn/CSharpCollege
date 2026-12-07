-- Схема PostgreSQL для ADO.NET-варианта LightsOutGame (база LightsOutGame.1.Dev.24.3.24.4).
-- Имена в кавычках регистрозависимые, как в запросах репозиториев.
-- Скрипт можно запускать повторно: существующие таблицы и данные не трогаются.
-- Обычно его запускает Database\setup-databases.ps1 в корне CSharpCollege-Master.

SET client_min_messages = warning;

create table if not exists "Users" (
    "Id"   serial primary key,
    "Name" text not null
);

create table if not exists "Games" (
    "Id"        serial primary key,
    "UserId"    integer not null references "Users" ("Id") on delete cascade,
    "MoveCount" integer not null default 0
);

create table if not exists "Cells" (
    "Id"     serial primary key,
    "GameId" integer not null references "Games" ("Id") on delete cascade,
    "Row"    integer not null,
    "Column" integer not null,
    "IsOn"   boolean not null
);

create index if not exists "IX_Games_UserId" on "Games" ("UserId");
create index if not exists "IX_Cells_GameId" on "Cells" ("GameId");

-- Начальные данные: игрок для входа и пользователи, на которые рассчитаны юнит-тесты
-- (тесты ищут хотя бы одного пользователя с именем TestUser0..TestUser99).
insert into "Users" ("Name")
select v.name
from (values ('Player'), ('TestUser1'), ('TestUser2')) as v(name)
where not exists (select 1 from "Users" u where u."Name" = v.name);

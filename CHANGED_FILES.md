# Изменённые и добавленные файлы

## Файлы, которые `apply_postgresql_ready.ps1` копирует в исходное дерево

1. `10. Game Client-Server/FifteenGame/FifteenGame.WebApi/Web.config` — строка `EFMain` вынесена в отдельный конфиг; исправлена регистрация `NpgsqlFactory` (убрана ошибочная жёсткая версия `4.1.3.0`); оставлены существующие binding redirects; отключён закомментированный SQL Server EF provider.
2. `10. Game Client-Server/FifteenGame/FifteenGame.WebApi/connectionStrings.config` — новый внешний файл подключения к `FifteenGame.2.Dev.24.3.24.4`, пароль заменён на `CHANGE_ME`.
3. `10. Game Client-Server/FifteenGame/FifteenGame.WebApi/FifteenGame.WebApi.csproj` — добавлен внешний файл подключения в контент публикации; убрана неиспользуемая ссылка `EntityFramework.SqlServer`.
4. `10. Game Client-Server/FifteenGame/FifteenGame.UnitTests/app.config` — тестовый конфиг использует внешний PostgreSQL connectionStrings и больше не регистрирует SQL Server provider.
5. `10. Game Client-Server/FifteenGame/FifteenGame.UnitTests/connectionStrings.config` — внешний конфиг тестового проекта с тем же именем `EFMain`.
6. `10. Game Client-Server/FifteenGame/FifteenGame.UnitTests/FifteenGame.UnitTests.csproj` — внешний конфиг копируется в output; убрана ссылка на отсутствующий и неиспользуемый `FifteenGame.DataAccess.csproj`; удалена SQL Server assembly reference.
7. `9. Game DB/EF/FifteenGame/FifteenGame.Common/FifteenGame.Common.csproj` — Ninject HintPath переведён на существующий package cache проекта 10.
8. `9. Game DB/EF/FifteenGame/FifteenGame.Business/FifteenGame.Business.csproj` — Ninject HintPath переведён на package cache проекта 10.
9. `9. Game DB/EF/FifteenGame/FifteenGame.DataAccess.EF/FifteenGame.DataAccess.EF.csproj` — EF/Npgsql/System HintPath и EF props/targets переведены на package cache проекта 10; убрана SQL Server assembly reference.

## Новые эксплуатационные файлы в `PostgreSQL_Ready/`

- `setup_database.sql` — создаёт только DB2, если базы ещё нет, затем запускает схему и seed.
- `create_database_schema.sql` — три реальные таблицы, PK, FK с каскадом, индексы, EF6 migration history с исходными snapshot blob из шести `.resx`.
- `seed_data.sql` — только подтверждённая миграцией запись `Admin` и коррекция sequence.
- `verify_database.sql` — диагностика таблиц, колонок, связей, индексов, EF migration history и Admin.
- `setup_database.bat` — запуск через PostgreSQL 16 `psql` с запросом пароля.
- `apply_postgresql_ready.ps1` / `.bat` — применение overlay к распакованному архиву.
- `README_POSTGRESQL.md` — полная инструкция.

## Не изменялись

- `FifteenGame.Server.sln` и бизнес-код проектa 10.
- Модели, репозитории, сервисы и шесть оригинальных EF migrations.
- `packages.config` и версии NuGet-пакетов.
- WPF-клиент, `FifteenGame.Client.sln`, проект 9 как отдельная самостоятельная задача.
- База `FifteenGame.1.Dev.24.3.24.4`.

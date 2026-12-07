# PostgreSQL для FifteenGame — Project 10 Game Client-Server

## 1. Что обнаружено в исходниках

Проверен проект `10. Game Client-Server`, его серверное решение `FifteenGame.Server.sln` и только те проекты из каталога `9. Game DB`, на которые серверное решение ссылается.

- Сервер и связанные проекты собраны под **.NET Framework 4.7.2**.
- Контекст: `FifteenGame.DataAccess.EF.DataContext.FifteenGameDataContext : DbContext`.
- Конструктор контекста явно вызывает `base("EFMain")`. Это фактически используемое имя строки подключения.
- `DbSet`: `Users`, `Games`, `Cells`; контекст задаёт схему PostgreSQL `public`.
- EF: `EntityFramework 6.5.2`.
- Провайдер EF6 для PostgreSQL: `EntityFramework6.Npgsql 6.4.3`.
- Драйвер PostgreSQL: `Npgsql 6.0.13`.
- В проекте 10 уже присутствует локальный каталог NuGet `FifteenGame/packages` с нужными версиями пакетов.
- Есть шесть Code First migrations: `Initial`, `GameTablesAdded`, `EntitiesLinked`, `FixModel`, `AddWinStreak`, `AddWinStreakFinal`. `AutomaticMigrationsEnabled = false`.
- Единственный seed из `Configuration.Seed()` — пользователь `Admin` с `Id = 1`.
- SQL-файлы исходного приложения для создания этой схемы не обнаружены.
- В исходном Web.config находились две строки (`Main` и `EFMain`) для разных БД. Код контекста использует только `EFMain`; она указывала на DB2. Исходный пароль из архива не перенесён в комплект.

### Итоговая модель данных

| Таблица | Поля | Связь |
|---|---|---|
| `public."Users"` | `Id integer PK`, `Name text NULL`, `WinStreak integer NOT NULL DEFAULT 0` | 1:N к Games |
| `public."Games"` | `Id integer PK`, `UserId integer NOT NULL`, `Money integer NOT NULL`, `TurnsPlayed integer NOT NULL` | FK `UserId` → `Users.Id`, ON DELETE CASCADE |
| `public."Cells"` | `Id integer PK`, `GameId integer NOT NULL`, `Row integer NOT NULL`, `Column integer NOT NULL`, `PeopleCount integer NOT NULL`, `HasShop boolean NOT NULL`, `IsVeggie boolean NOT NULL`, `IsRevealed boolean NOT NULL` | FK `GameId` → `Games.Id`, ON DELETE CASCADE |

Идентификаторы создаются PostgreSQL `SERIAL`-последовательностями. Индексы по `Games.UserId` и `Cells.GameId` соответствуют миграции `EntitiesLinked`.

## 2. Почему были подготовлены правки зависимостей

Серверное solution ссылается на `FifteenGame.Common`, `FifteenGame.Business` и `FifteenGame.DataAccess.EF` внутри дерева проекта 9. Их `.csproj` указывали `HintPath` / EF build imports в `..\packages`, но такого каталога в архиве рядом с этими проектами нет. При этом одинаковые нужные пакеты уже есть в `10. Game Client-Server/FifteenGame/packages`. Overlay исправляет только эти пути на существующий общий каталог.

Также в `FifteenGame.UnitTests.csproj` была ссылка на отсутствующий `FifteenGame.DataAccess.csproj`; исходники тестов используют EF-репозитории из `FifteenGame.DataAccess.EF`, поэтому устаревшая ссылка убрана. Неиспользуемые ссылки на `EntityFramework.SqlServer` удалены из серверной конфигурации проектов; SQL Server не регистрируется как provider.

Пакетные версии сохранены, без массового обновления: EF 6.5.2, EF6.Npgsql 6.4.3, Npgsql 6.0.13, Ninject 3.3.6, ASP.NET Web API/MVC 5.2.9, Newtonsoft.Json 13.0.3, Antlr 3.5.0.2, Swashbuckle.Core 5.6.0 и используемые транзитивные System.* assemblies.

По метаданным NuGet у `EntityFramework6.Npgsql 6.4.3` для .NET Framework 4.6.1 заявлены минимумы EF >= 6.4.0 и Npgsql >= 4.1.3; выбранные в архиве EF 6.5.2 и Npgsql 6.0.13 эти минимумы удовлетворяют. Сам EF6 provider помечен проектом Npgsql как legacy и больше активно не развивается, поэтому версии оставлены ради совместимости старого приложения, но фактическую работу соединения нужно подтвердить на машине запуска. См. [NuGet dependencies](https://www.nuget.org/packages/EntityFramework6.Npgsql/6.4.3) и [статус EF6 provider](https://github.com/npgsql/EntityFramework6.Npgsql).

## 3. Порядок применения

### Шаг 1 — распакуйте архив

Распакуйте исходный RAR так, чтобы папки `9. Game DB` и `10. Game Client-Server` оставались соседними в одной корневой папке. Не переносите проекты из их исходных относительных путей.

### Шаг 2 — примените исправленные файлы

Запустите `apply_postgresql_ready.bat` из этой папки и укажите корень распакованного архива (папку, внутри которой находятся обе папки `9. Game DB` и `10. Game Client-Server`).

Либо выполните PowerShell:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\apply_postgresql_ready.ps1 -RepositoryRoot "D:\Projects\Projects.24.3.24.4"
```

Скрипт копирует только файлы из `overlay/`. Перечень приведён в `CHANGED_FILES.md`.

### Шаг 3 — задайте пароль PostgreSQL

Откройте и отредактируйте оба файла после применения overlay:

- `10. Game Client-Server/FifteenGame/FifteenGame.WebApi/connectionStrings.config` — обязательно для Web API;
- `10. Game Client-Server/FifteenGame/FifteenGame.UnitTests/connectionStrings.config` — для запуска тестов.

В строке `EFMain` замените `CHANGE_ME` на пароль пользователя `postgres`:

```xml
<add name="EFMain"
     connectionString="Server=localhost;Port=5432;Database=FifteenGame.2.Dev.24.3.24.4;User Id=postgres;Password=ВАШ_ПАРОЛЬ;"
     providerName="Npgsql" />
```

Пароль хранится во внешнем config-файле, а не в `.cs` или `.csproj`. Не добавляйте реальные пароли в Git и не отправляйте эти config-файлы в публичные репозитории.

### Шаг 4 — создайте схему и seed

Проверьте, что служба PostgreSQL 16 запущена и в PATH доступен `psql` (или установлен по стандартному пути `%ProgramFiles%\PostgreSQL\16\bin\psql.exe`). Затем запустите:

```bat
setup_database.bat
```

Скрипт подключается к служебной базе `postgres` под `postgres`, просит пароль и:

1. создаёт только `FifteenGame.2.Dev.24.3.24.4`, если её ещё нет;
2. переключается на эту базу;
3. создаёт таблицы/связи/индексы;
4. создаёт EF6 `__MigrationHistory` и записывает шесть настоящих compressed model snapshots из `.resx` миграций;
5. добавляет `Admin`, только если `Id=1` ещё не занят.

Скрипт не удаляет таблицы и строки. Повторный запуск не перезаписывает существующего пользователя `Id=1`. База `FifteenGame.1.Dev.24.3.24.4` не используется и не изменяется.

**Оговорка для уже существующей схемы:** скрипт рассчитан на новую/пустую базу или уже приведённую к финальной модели. Если обнаружит старую схему с `Cells.Value` или `Games.MoveCount` (до миграции `FixModel`) либо не хватает обязательных финальных колонок, он остановится и не будет искусственно помечать EF migrations применёнными. Это сделано намеренно, чтобы не удалять и не переинтерпретировать пользовательские данные. Для такой базы применяйте штатные EF6 migrations (см. раздел 6).

### Шаг 5 — проверьте БД

Подключитесь к DB2 и выполните `verify_database.sql`, например:

```bat
psql -h localhost -p 5432 -U postgres -d "FifteenGame.2.Dev.24.3.24.4" -W -X -v ON_ERROR_STOP=1 -f verify_database.sql
```

Ожидается: три сущностные таблицы, две FK с `ON DELETE CASCADE`, индексы `IX_UserId` и `IX_GameId`, шесть строк в `__MigrationHistory`, пользователь `Admin`.

## 4. Сборка серверного решения

Откройте `10. Game Client-Server/FifteenGame/FifteenGame.Server.sln` в Visual Studio с установленным **.NET Framework 4.7.2 Developer Pack / Targeting Pack**. Сделайте `FifteenGame.WebApi` стартовым проектом и соберите конфигурацию Debug.

Восстановление NuGet обычно не должно требоваться для пакетов, уже лежащих в `FifteenGame/packages`, а для трёх проектов из проекта 9 overlay чинит пути к этому каталогу. Если Visual Studio всё же сообщает о пропущенном пакете — выполните Restore NuGet Packages для серверного solution, не обновляя версии автоматически.

Запуск: `FifteenGame.WebApi` через IIS Express (или IIS). API доступно по локальному URL, который назначен Web API проекту в Visual Studio. Для первичной проверки PostgreSQL вызовите `GET /api/users/get-all` — соответствующий action использует сервис/репозиторий и обращается к `FifteenGameDataContext`. Точный базовый URL зависит от локальных настроек IIS Express.

## 5. Проверка EF и connection string

- `FifteenGameDataContext()` использует только `EFMain`.
- Web.config указывает на внешний `connectionStrings.config`.
- В строке подключения `providerName="Npgsql"`.
- Entity Framework регистрирует `Npgsql.NpgsqlServices, EntityFramework6.Npgsql` и `Npgsql.NpgsqlConnectionFactory`.
- `system.data` регистрирует `Npgsql.NpgsqlFactory, Npgsql` без неподходящей привязки к старой версии `4.1.3.0`.
- Npgsql binding redirect направляет на `6.0.13.0` (из исходного Web.config).

## 6. Штатный запуск EF6 migrations для существующей/старой БД

Если DB2 уже содержит старые данные/схему, не запускайте поверх неё ручной SQL bootstrap. Сначала сделайте резервную копию БД. Затем в Visual Studio откройте **Tools → NuGet Package Manager → Package Manager Console**, задайте Default project `FifteenGame.DataAccess.EF` и выполните:

```powershell
Update-Database -ProjectName FifteenGame.DataAccess.EF -StartUpProjectName FifteenGame.WebApi -ConfigurationTypeName FifteenGame.DataAccess.EF.Migrations.Configuration -ConnectionStringName EFMain -Verbose
```

Эта команда использует исходные миграции проекта и `EFMain` из Web.config. Не выполняйте её одновременно с ручным созданием схемы на неинициализированной/частично заполненной БД. После SQL bootstrap с корректной `__MigrationHistory` команда должна видеть миграции как применённые; это поведение следует проверить в вашей Visual Studio / Npgsql среде.

## 7. Что было и не было проверено здесь

Выполнены статические проверки:

- распакованы и изучены исходники проекта 10 и исходные проекты 9, на которые указывает server solution;
- XML-конфигурации и `.csproj` из overlay разобраны XML-парсером;
- проверены реальные `DbContext`, сущности, шесть migration classes, `Configuration.Seed()` и ресурсы `.resx`;
- все шесть snapshot blob успешно декодируются из Base64 и проходят GZip decompression;
- относительные пути DLL/EF targets и project references проверены по структуре распакованного архива;
- в overlay отсутствуют пароль из архива и активные SQL Server provider registrations;
- целевая база в скриптах одна: `FifteenGame.2.Dev.24.3.24.4`.

**Не выполнено:** сборка C# решения под Windows/.NET Framework, реальное соединение с PostgreSQL, исполнение SQL на PostgreSQL 16 и запуск IIS Express. В среде подготовки отсутствуют `msbuild`, .NET Framework 4.7.2, `psql` и сервер PostgreSQL. Поэтому комплект не объявляется фактически собранным/запущенным; SQL и конфиги подготовлены и статически проверены, но итоговый runtime test нужно сделать на вашей Windows-машине.

## 8. Что остаётся сделать

1. Распаковать исходный архив в исходном дереве папок.
2. Применить overlay.
3. Вписать пароль в Web API `connectionStrings.config` (и тестовый config при необходимости).
4. Запустить `setup_database.bat`.
5. Проверить `verify_database.sql`.
6. Собрать и запустить `FifteenGame.Server.sln` → `FifteenGame.WebApi`.

Полный список изменений: `CHANGED_FILES.md`.

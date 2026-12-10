# Lab09 — Game 2048 + PostgreSQL

**Change:** game is **2048** (not пятнашки); persistence via **PostgreSQL** (users + game sessions + scores).

## Prerequisites
- PostgreSQL 14+ running locally
- Apply schema (creates DB `game2048_lab`):

```bash
psql -U postgres -f sql/01_schema.sql
psql -U postgres -d game2048_lab -f sql/01b_tables.sql
psql -U postgres -d game2048_lab -f sql/02_sample_data.sql
```

## Connection string
Edit `Game2048.Db/appsettings.json` or set env `ConnectionStrings__Main`.

## Visual Studio
Откройте `Game2048.Db.sln`. Запускаемый проект: **Game2048.Wpf** (не Core/Business/Db).  
ПКМ по **Game2048.Wpf** → **Назначить запускаемым проектом** → **F5**.  
Нужен .NET 8 (+ Desktop для WinForms/WPF): https://dotnet.microsoft.com/download/dotnet/8.0

## Run
```bash
dotnet run --project Game2048.Db.Console   # Linux OK if Postgres up
dotnet run --project Game2048.Wpf          # Windows
```

# Lab10 — Game 2048 Client-Server + PostgreSQL

**Change:** client-server пятнашки → **2048** REST API; server stores games in **PostgreSQL**. Leaderboard at `GET /api/scores/top`.

## SQL
```bash
psql -U postgres -f sql/01_schema.sql
psql -U postgres -d game2048_api -f sql/01b_tables.sql
```

## Visual Studio
Откройте `Game2048.ClientServer.sln`. Запускаемый проект: **Game2048.Api** (не Core/Business/Db).  
ПКМ по **Game2048.Api** → **Назначить запускаемым проектом** → **F5**.  
Нужен .NET 8 (+ Desktop для WinForms/WPF): https://dotnet.microsoft.com/download/dotnet/8.0

## Run API (Linux/Windows)
```bash
cd Game2048.Api
# optional:
# export ConnectionStrings__Main='Host=localhost;Port=5432;Database=game2048_api;Username=postgres;Password=Qwerty123'
dotnet run
```
Swagger UI: `/swagger` (default `http://localhost:5080`)

## Run WPF client (Windows)
```bash
dotnet run --project Game2048.Client
```
Client uses `http://localhost:5080`.

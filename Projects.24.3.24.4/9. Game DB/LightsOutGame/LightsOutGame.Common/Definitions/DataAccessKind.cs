namespace LightsOutGame.Common.Definitions;

/// <summary>Какой слой доступа к данным использовать (задаётся в appsettings.json).</summary>
public enum DataAccessKind
{
    /// <summary>ADO.NET: SQL-запросы через Npgsql.</summary>
    AdoNet,

    /// <summary>Entity Framework Core с миграциями.</summary>
    EF,
}

namespace LightsOutGame.Business.Models;

/// <summary>
/// Партия в виде простых данных, чтобы её можно было сохранить (в сессию, файл, базу) и восстановить.
/// Lights — строка из '0' и '1' по строкам поля, History — нажатые клетки по порядку.
/// </summary>
public record GameSnapshot(
    int Size,
    Difficulty Difficulty,
    string Lights,
    IReadOnlyList<CellPosition> History,
    DateTime StartedAt,
    DateTime? FinishedAt);

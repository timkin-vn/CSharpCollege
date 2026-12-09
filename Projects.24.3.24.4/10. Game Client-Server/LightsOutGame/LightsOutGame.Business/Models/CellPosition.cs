namespace LightsOutGame.Business.Models;

/// <summary>Клетка поля: строка и столбец, считая с нуля.</summary>
public readonly record struct CellPosition(int Row, int Column);

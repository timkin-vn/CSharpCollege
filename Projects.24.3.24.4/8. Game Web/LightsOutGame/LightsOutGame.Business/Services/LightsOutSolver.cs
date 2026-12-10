using LightsOutGame.Business.Models;

namespace LightsOutGame.Business.Services;

/// <summary>
/// Решатель Lights Out. Нажатие клетки дважды ничего не меняет, а порядок нажатий не важен,
/// поэтому решение — это множество клеток, которые надо нажать по одному разу.
/// Ищется методом Гаусса над полем из двух элементов (сложение = XOR).
/// </summary>
public static class LightsOutSolver
{
    /// <summary>
    /// Возвращает клетки, которые надо нажать, чтобы погасить все лампочки, с наименьшим числом нажатий;
    /// null, если поле решить нельзя.
    /// </summary>
    public static IReadOnlyList<CellPosition>? Solve(bool[,] lights)
    {
        var size = lights.GetLength(0);
        var n = size * size;

        // строка i матрицы: какие нажатия меняют лампочку i; последний столбец — горит ли она сейчас
        var matrix = new bool[n, n + 1];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var i = row * size + column;
                matrix[i, i] = true;
                if (row > 0) matrix[i, i - size] = true;
                if (row < size - 1) matrix[i, i + size] = true;
                if (column > 0) matrix[i, i - 1] = true;
                if (column < size - 1) matrix[i, i + 1] = true;
                matrix[i, n] = lights[row, column];
            }
        }

        var pivotColumns = new List<int>();
        var pivotRow = 0;
        for (var column = 0; column < n && pivotRow < n; column++)
        {
            var found = -1;
            for (var r = pivotRow; r < n; r++)
            {
                if (matrix[r, column])
                {
                    found = r;
                    break;
                }
            }

            if (found < 0)
            {
                continue;
            }

            SwapRows(matrix, found, pivotRow, n + 1);
            for (var r = 0; r < n; r++)
            {
                if (r != pivotRow && matrix[r, column])
                {
                    XorRows(matrix, r, pivotRow, n + 1);
                }
            }

            pivotColumns.Add(column);
            pivotRow++;
        }

        // строка вида 0 = 1 — решения нет
        for (var r = pivotRow; r < n; r++)
        {
            if (matrix[r, n])
            {
                return null;
            }
        }

        var freeColumns = Enumerable.Range(0, n).Except(pivotColumns).ToList();
        bool[]? best = null;
        var bestCount = int.MaxValue;

        // свободных переменных немного (у поля 5×5 их две), поэтому перебираем все их значения
        for (long mask = 0; mask < 1L << freeColumns.Count; mask++)
        {
            var presses = new bool[n];
            for (var k = 0; k < freeColumns.Count; k++)
            {
                presses[freeColumns[k]] = (mask & (1L << k)) != 0;
            }

            for (var k = 0; k < pivotColumns.Count; k++)
            {
                var value = matrix[k, n];
                foreach (var free in freeColumns)
                {
                    if (matrix[k, free] && presses[free])
                    {
                        value = !value;
                    }
                }

                presses[pivotColumns[k]] = value;
            }

            var count = presses.Count(p => p);
            if (count < bestCount)
            {
                bestCount = count;
                best = presses;
            }
        }

        return best!
            .Select((pressed, index) => (pressed, index))
            .Where(p => p.pressed)
            .Select(p => new CellPosition(p.index / size, p.index % size))
            .ToList();
    }

    private static void SwapRows(bool[,] m, int a, int b, int width)
    {
        if (a == b)
        {
            return;
        }

        for (var c = 0; c < width; c++)
        {
            (m[a, c], m[b, c]) = (m[b, c], m[a, c]);
        }
    }

    private static void XorRows(bool[,] m, int target, int source, int width)
    {
        for (var c = 0; c < width; c++)
        {
            m[target, c] ^= m[source, c];
        }
    }
}

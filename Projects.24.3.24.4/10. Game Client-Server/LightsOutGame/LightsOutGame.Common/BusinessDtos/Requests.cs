namespace LightsOutGame.Common.BusinessDtos;

/// <summary>Вход: имя игрока. Если игрока нет, он создаётся.</summary>
public class LoginRequest
{
    /// <summary>Имя игрока (1–50 символов).</summary>
    public string Name { get; set; } = string.Empty;
}

/// <summary>Новая партия.</summary>
public class NewGameRequest
{
    /// <summary>Id игрока.</summary>
    public int PlayerId { get; set; }

    /// <summary>Размер поля (4–7).</summary>
    public int Size { get; set; } = 5;

    /// <summary>0 — лёгкая, 1 — средняя, 2 — сложная.</summary>
    public int Difficulty { get; set; } = 1;
}

/// <summary>Ход: нажатие на лампочку.</summary>
public class PressRequest
{
    /// <summary>Строка, с нуля.</summary>
    public int Row { get; set; }

    /// <summary>Столбец, с нуля.</summary>
    public int Column { get; set; }
}

/// <summary>Подсказка: какую лампочку нажать.</summary>
public class HintReply
{
    /// <summary>Строка, с нуля.</summary>
    public int Row { get; set; }

    /// <summary>Столбец, с нуля.</summary>
    public int Column { get; set; }

    /// <summary>Сколько ходов минимум осталось до победы.</summary>
    public int MovesLeft { get; set; }
}

using TicTacToe.Business.Models;

namespace TicTacToe.Wpf.ViewModels
{
    /// <summary>
    /// Пункт списка режимов игры.
    /// </summary>
    public class ModeOption
    {
        public GameMode Mode { get; set; }

        public string Name { get; set; }

        public static ModeOption[] All { get; } =
        {
            new ModeOption { Mode = GameMode.TwoPlayers, Name = "Два игрока" },
            new ModeOption { Mode = GameMode.ComputerEasy, Name = "Компьютер (лёгкий)" },
            new ModeOption { Mode = GameMode.ComputerHard, Name = "Компьютер (сложный)" },
        };
    }
}

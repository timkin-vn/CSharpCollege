using System.Collections.Generic;

namespace FifteenGame.Web.Models
{
    public class GameViewModel
    {
        public List<CellViewModel> Cells { get; set; } = new List<CellViewModel>();
        public string StatusMessage { get; set; } = "Ваш ход (X)";
        public bool IsGameOver { get; set; }
        public int Difficulty { get; set; } = 1; // 0 = Легко, 1 = Сложно, 2 = Невозможно
        public int PlayerWins { get; set; }
        public int BotWins { get; set; }
        public int Draws { get; set; }
    }
}

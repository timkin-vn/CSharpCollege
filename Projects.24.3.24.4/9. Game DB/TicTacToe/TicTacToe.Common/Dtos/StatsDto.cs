namespace TicTacToe.Common.Dtos
{
    /// <summary>
    /// Итоги законченных партий игрока. Игрок всегда играет крестиками.
    /// </summary>
    public class StatsDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public int XWins { get; set; }

        public int OWins { get; set; }

        public int Draws { get; set; }

        public int Total => XWins + OWins + Draws;
    }
}

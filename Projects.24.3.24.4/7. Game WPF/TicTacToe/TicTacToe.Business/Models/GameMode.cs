namespace TicTacToe.Business.Models
{
    public enum GameMode
    {
        /// <summary>
        /// Два игрока за одним компьютером.
        /// </summary>
        TwoPlayers,

        /// <summary>
        /// Против компьютера: выигрывает, если может, мешает выиграть, иначе ходит наугад.
        /// </summary>
        ComputerEasy,

        /// <summary>
        /// Против компьютера: перебирает все ходы до конца игры и не ошибается.
        /// </summary>
        ComputerHard,
    }
}

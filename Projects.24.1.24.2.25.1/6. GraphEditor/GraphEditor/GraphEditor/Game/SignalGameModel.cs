namespace GraphEditor.Game
{
    public sealed class SignalGameModel
    {
        public const int BoardSize = 5;

        private readonly bool[,] _cells = new bool[BoardSize, BoardSize];

        public int MovesUsed { get; internal set; }

        public int MoveLimit { get; internal set; }

        public bool IsWon { get; internal set; }

        public bool IsLost { get; internal set; }

        public bool IsFinished
        {
            get { return IsWon || IsLost; }
        }

        public bool IsLit(int row, int column)
        {
            return _cells[row, column];
        }

        internal void Toggle(int row, int column)
        {
            _cells[row, column] = !_cells[row, column];
        }

        internal bool AreAllCellsDark()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    if (_cells[row, column])
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}

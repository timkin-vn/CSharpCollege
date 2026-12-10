namespace Game2048.Business
{

    public class GameModel
    {
        public const int Size = 4;

        public int[,] Field { get; set; }
        public int Score { get; set; }
        public int MoveCount { get; set; }

        public GameModel()
        {
            Field = new int[Size, Size];
            Score = 0;
            MoveCount = 0;
        }

        public GameModel Clone()
        {
            var copy = new GameModel
            {
                Score = Score,
                MoveCount = MoveCount
            };

            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    copy.Field[r, c] = Field[r, c];

            return copy;
        }
    }
}

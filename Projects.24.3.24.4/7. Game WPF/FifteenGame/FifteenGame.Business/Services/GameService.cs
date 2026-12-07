using FifteenGame.Business.Models;
using System;

namespace FifteenGame.Business.Services
{
    public class GameService
    {
        private readonly Random _random = new Random();

        public void Shuffle(GameModel model)
        {
            for (int r = 0; r < GameModel.RowCount; r++)
            {
                for (int c = 0; c < GameModel.ColumnCount; c++)
                {
                    model[r, c] = _random.Next(2);
                }
            }
        }

        public void ToggleLamp(GameModel model, int row, int column)
        {
            ToggleSingle(model, row, column);

            ToggleSingle(model, row - 1, column);
            ToggleSingle(model, row + 1, column);
            ToggleSingle(model, row, column - 1);
            ToggleSingle(model, row, column + 1);
        }

        private void ToggleSingle(GameModel model, int r, int c)
        {
            if (r >= 0 && r < GameModel.RowCount && c >= 0 && c < GameModel.ColumnCount)
            {
                model[r, c] = model[r, c] == 0 ? 1 : 0;
            }
        }

        public bool IsGameOver(GameModel model)
        {
            for (int r = 0; r < GameModel.RowCount; r++)
            {
                for (int c = 0; c < GameModel.ColumnCount; c++)
                {
                    if (model[r, c] == 1) return false;
                }
            }
            return true;
        }

        public void MakeMove(GameModel model, object direction)
        {
        }
    }
}

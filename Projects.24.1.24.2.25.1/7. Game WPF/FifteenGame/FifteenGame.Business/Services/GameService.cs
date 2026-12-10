using FifteenGame.Business.Models;
using System;
using System.Collections.Generic;

namespace FifteenGame.Business.Services
{
    public class GameService
    {
        private const int ScrambleMoveCount = 9;
        private readonly Random _random = new Random();

        public void Initialize(GameModel model)
        {
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    model[row, column] = GameModel.DarkCellValue;
                }
            }

            var positions = new List<int>();
            for (int position = 0; position < GameModel.RowCount * GameModel.ColumnCount; position++)
            {
                positions.Add(position);
            }

            for (int index = 0; index < ScrambleMoveCount; index++)
            {
                int swapIndex = _random.Next(index, positions.Count);
                int position = positions[swapIndex];
                positions[swapIndex] = positions[index];
                positions[index] = position;

                TogglePattern(model, position / GameModel.ColumnCount, position % GameModel.ColumnCount);
            }

            if (IsSolved(model))
            {
                TogglePattern(model, GameModel.RowCount / 2, GameModel.ColumnCount / 2);
            }

            model.MovesUsed = 0;
        }

        public bool MakeMove(GameModel model, int row, int column)
        {
            if (model == null || model.IsFinished ||
                row < 0 || row >= GameModel.RowCount ||
                column < 0 || column >= GameModel.ColumnCount)
            {
                return false;
            }

            TogglePattern(model, row, column);
            model.MovesUsed++;
            return true;
        }

        public bool IsGameOver(GameModel model)
        {
            return model == null || model.IsFinished;
        }

        public static bool IsRelayCell(int row, int column)
        {
            return (row == 1 || row == 3) && (column == 1 || column == 3);
        }

        private static bool IsSolved(GameModel model)
        {
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    if (model[row, column] != GameModel.DarkCellValue)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static void TogglePattern(GameModel model, int row, int column)
        {
            model.Toggle(row, column);

            if (row > 0) model.Toggle(row - 1, column);
            if (row < GameModel.RowCount - 1) model.Toggle(row + 1, column);
            if (column > 0) model.Toggle(row, column - 1);
            if (column < GameModel.ColumnCount - 1) model.Toggle(row, column + 1);

            if (!IsRelayCell(row, column))
            {
                return;
            }

            model.Toggle(row - 1, column - 1);
            model.Toggle(row - 1, column + 1);
            model.Toggle(row + 1, column - 1);
            model.Toggle(row + 1, column + 1);
        }
    }
}

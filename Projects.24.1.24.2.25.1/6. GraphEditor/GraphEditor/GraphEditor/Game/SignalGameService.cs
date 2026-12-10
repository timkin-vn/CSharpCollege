using System;
using System.Collections.Generic;

namespace GraphEditor.Game
{
    public sealed class SignalGameService
    {
        public const int MoveLimit = 15;

        private const int ScrambleMoveCount = 9;
        private readonly Random _random = new Random();

        public SignalGameModel CreateNewGame()
        {
            var model = new SignalGameModel
            {
                MoveLimit = MoveLimit,
            };

            var positions = new List<int>();
            for (int position = 0; position < SignalGameModel.BoardSize * SignalGameModel.BoardSize; position++)
            {
                positions.Add(position);
            }

for (int index = 0; index < ScrambleMoveCount; index++)
            {
                int swapIndex = _random.Next(index, positions.Count);
                int position = positions[swapIndex];
                positions[swapIndex] = positions[index];
                positions[index] = position;

                ToggleCross(model, position / SignalGameModel.BoardSize, position % SignalGameModel.BoardSize);
            }

if (model.AreAllCellsDark())
            {
                ToggleCross(model, SignalGameModel.BoardSize / 2, SignalGameModel.BoardSize / 2);
            }

            return model;
        }

        public static bool IsRelayCell(int row, int column)
        {
            return (row == 1 || row == 3) && (column == 1 || column == 3);
        }

        public bool MakeMove(SignalGameModel model, int row, int column)
        {
            if (model == null || model.IsFinished ||
                row < 0 || row >= SignalGameModel.BoardSize ||
                column < 0 || column >= SignalGameModel.BoardSize)
            {
                return false;
            }

            ToggleCross(model, row, column);
            model.MovesUsed++;

            if (model.AreAllCellsDark())
            {
                model.IsWon = true;
            }
            else if (model.MovesUsed >= model.MoveLimit)
            {
                model.IsLost = true;
            }

            return true;
        }

        private static void ToggleCross(SignalGameModel model, int row, int column)
        {
            model.Toggle(row, column);

            if (row > 0)
            {
                model.Toggle(row - 1, column);
            }

            if (row < SignalGameModel.BoardSize - 1)
            {
                model.Toggle(row + 1, column);
            }

            if (column > 0)
            {
                model.Toggle(row, column - 1);
            }

            if (column < SignalGameModel.BoardSize - 1)
            {
                model.Toggle(row, column + 1);
            }

            if (IsRelayCell(row, column))
            {
                for (int rowOffset = -1; rowOffset <= 1; rowOffset += 2)
                {
                    for (int columnOffset = -1; columnOffset <= 1; columnOffset += 2)
                    {
                        model.Toggle(row + rowOffset, column + columnOffset);
                    }
                }
            }
        }
    }
}

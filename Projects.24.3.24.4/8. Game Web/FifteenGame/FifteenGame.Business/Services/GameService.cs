using FifteenGame.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Business.Services
{
    public class GameService
    {
        public void Initialize(GameModel model)
        {
            int value = 1;
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    model[row, column] = value++;
                }
            }

            model[GameModel.RowCount - 1, GameModel.ColumnCount - 1] = GameModel.FreeCellValue;
            model.FreeCellRow = GameModel.RowCount - 1;
            model.FreeCellColumn = GameModel.ColumnCount - 1;
        }

        public bool MakeMove(GameModel model, MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Left:
                    if (model.FreeCellColumn == GameModel.ColumnCount - 1)
                    {
                        return false;
                    }

                    model[model.FreeCellRow, model.FreeCellColumn] = model[model.FreeCellRow, model.FreeCellColumn + 1];
                    model[model.FreeCellRow, model.FreeCellColumn + 1] = GameModel.FreeCellValue;
                    model.FreeCellColumn++;
                    return true;

                case MoveDirection.Right:
                    if (model.FreeCellColumn == 0)
                    {
                        return false;
                    }

                    model[model.FreeCellRow, model.FreeCellColumn] = model[model.FreeCellRow, model.FreeCellColumn - 1];
                    model[model.FreeCellRow, model.FreeCellColumn - 1] = GameModel.FreeCellValue;
                    model.FreeCellColumn--;
                    return true;

                case MoveDirection.Up:
                    if (model.FreeCellRow == GameModel.RowCount - 1)
                    {
                        return false;
                    }

                    model[model.FreeCellRow, model.FreeCellColumn] = model[model.FreeCellRow + 1, model.FreeCellColumn];
                    model[model.FreeCellRow + 1, model.FreeCellColumn] = GameModel.FreeCellValue;
                    model.FreeCellRow++;
                    return true;

                case MoveDirection.Down:
                    if (model.FreeCellRow == 0)
                    {
                        return false;
                    }

                    model[model.FreeCellRow, model.FreeCellColumn] = model[model.FreeCellRow - 1, model.FreeCellColumn];
                    model[model.FreeCellRow - 1, model.FreeCellColumn] = GameModel.FreeCellValue;
                    model.FreeCellRow--;
                    return true;
            }

            return false;
        }

        public void Shuffle(GameModel model)
        {
            Shuffle(model, 1000);
        }

        public void Shuffle(GameModel model, int steps)
        {
            Initialize(model);

            var rnd = new Random();
            MoveDirection lastOpposite = MoveDirection.None;
            int done = 0;
            int guard = 0;
            while (done < steps && guard < steps * 10)
            {
                guard++;
                var nextMove = (MoveDirection)(rnd.Next(4) + 1);
                if (nextMove == lastOpposite)
                {
                    continue;
                }

                if (MakeMove(model, nextMove))
                {
                    done++;
                    lastOpposite = GetOpposite(nextMove);
                }
            }
        }

        private static MoveDirection GetOpposite(MoveDirection dir)
        {
            switch (dir)
            {
                case MoveDirection.Left: return MoveDirection.Right;
                case MoveDirection.Right: return MoveDirection.Left;
                case MoveDirection.Up: return MoveDirection.Down;
                case MoveDirection.Down: return MoveDirection.Up;
                default: return MoveDirection.None;
            }
        }

        public bool IsGameOver(GameModel model)
        {
            int freeCellRow = model.FreeCellRow;
            if (freeCellRow != GameModel.RowCount - 1)
            {
                return false;
            }

            int freeCellColumn = model.FreeCellColumn;
            if (freeCellColumn != GameModel.ColumnCount - 1)
            {
                return false;
            }

            int value = 1;
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    if (row == freeCellRow && column == freeCellColumn)
                    {
                        return model[row, column] == GameModel.FreeCellValue;
                    }
                    else if (model[row, column] != value++)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}

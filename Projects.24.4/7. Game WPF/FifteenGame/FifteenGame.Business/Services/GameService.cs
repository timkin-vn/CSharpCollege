using FifteenGame.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FifteenGame.Business.Services
{
    public class GameService
    {
        public void Initialize(GameModel model)
        {
            var cards = Enumerable.Range(1, 8).SelectMany(value => new[] { value, value }).ToList();
            var random = new Random();
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int value = cards[i];
                cards[i] = cards[j];
                cards[j] = value;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                model[i / GameModel.ColumnCount, i % GameModel.ColumnCount] = cards[i];
            }
            model.MoveCount = 0;
        }

        public bool MakeMove(GameModel model, MoveDirection direction)
        {
            int cardIndex = (int)direction - 1;
            if (cardIndex < 0 || cardIndex >= GameModel.RowCount * GameModel.ColumnCount)
            {
                return false;
            }

            int row = cardIndex / GameModel.ColumnCount;
            int column = cardIndex % GameModel.ColumnCount;
            int selected = model[row, column];
            if (selected <= 0 || selected >= 100)
            {
                return false;
            }

            int previousRow = -1;
            int previousColumn = -1;
            for (int currentRow = 0; currentRow < GameModel.RowCount; currentRow++)
            {
                for (int currentColumn = 0; currentColumn < GameModel.ColumnCount; currentColumn++)
                {
                    if (model[currentRow, currentColumn] < 0)
                    {
                        previousRow = currentRow;
                        previousColumn = currentColumn;
                    }
                }
            }

            if (previousRow >= 0)
            {
                model.MoveCount++;
                int previousValue = -model[previousRow, previousColumn];
                if (previousValue == selected)
                {
                    model[previousRow, previousColumn] = 100 + previousValue;
                    model[row, column] = 100 + selected;
                }
                else
                {
                    model[previousRow, previousColumn] = previousValue;
                }
                return true;
            }

            model[row, column] = -selected;
            return true;
        }

        public bool IsGameOver(GameModel model)
        {
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    if (model[row, column] < 100)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}

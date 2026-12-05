using CardFile.DataStore.Dtos;
using CardFile.DataStore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CardFile.DataStore.DataCollection
{
    public class CardCollection
    {
        private readonly List<CardDto> _cards = new List<CardDto>();

        internal int NextId { get; set; } = 8;

        public CardCollection()
        {
            _cards.Add(new CardDto
            {
                Id = 1,
                FirstName = "Фантастика / Приключения",
                MiddleName = "Дени Вильнёв",
                LastName = "Дюна: Мессия",
                BirthDate = new DateTime(2026, 12, 18),
                Department = "Зал №1 (IMAX)",
                Position = "IMAX 3D",
                EmploymentDate = new DateTime(2026, 12, 18),
                DismissalDate = null,
                Salary = 1800m,
                Email = "16+"
            });
            _cards.Add(new CardDto
            {
                Id = 2,
                FirstName = "Фантастика / Экшн",
                MiddleName = "Энтони и Джо Руссо",
                LastName = "Мстители: Судный день",
                BirthDate = new DateTime(2026, 12, 18),
                Department = "Зал №2 (VIP Lounge)",
                Position = "Dolby Atmos 3D",
                EmploymentDate = new DateTime(2026, 12, 18),
                DismissalDate = null,
                Salary = 2800m,
                Email = "16+"
            });
            _cards.Add(new CardDto
            {
                Id = 3,
                FirstName = "Новогодняя комедия",
                MiddleName = "Александр Котт",
                LastName = "Ёлки 13",
                BirthDate = new DateTime(2026, 12, 17),
                Department = "Зал №3 (Премьерный)",
                Position = "2D",
                EmploymentDate = new DateTime(2026, 12, 17),
                DismissalDate = null,
                Salary = 750m,
                Email = "12+"
            });
            _cards.Add(new CardDto
            {
                Id = 4,
                FirstName = "Рождественская мелодрама",
                MiddleName = "Михаил Локшин",
                LastName = "Серебряные коньки: Новогодняя ночь",
                BirthDate = new DateTime(2026, 12, 24),
                Department = "Зал №2 (VIP Lounge)",
                Position = "Dolby Vision",
                EmploymentDate = new DateTime(2026, 12, 24),
                DismissalDate = null,
                Salary = 1950m,
                Email = "12+"
            });
            _cards.Add(new CardDto
            {
                Id = 5,
                FirstName = "Рождественское фэнтези",
                MiddleName = "Роберт Земекис",
                LastName = "Рождественская история",
                BirthDate = new DateTime(2026, 12, 25),
                Department = "Зал №1 (IMAX)",
                Position = "IMAX 3D",
                EmploymentDate = new DateTime(2026, 12, 25),
                DismissalDate = null,
                Salary = 1100m,
                Email = "6+"
            });
            _cards.Add(new CardDto
            {
                Id = 6,
                FirstName = "Семейная комедия",
                MiddleName = "Крис Коламбус",
                LastName = "Один дома (Новогодний спецпоказ)",
                BirthDate = new DateTime(2026, 12, 30),
                Department = "Зал №4 (Уютный)",
                Position = "2D Реставрация",
                EmploymentDate = new DateTime(2026, 12, 30),
                DismissalDate = null,
                Salary = 550m,
                Email = "0+"
            });
            _cards.Add(new CardDto
            {
                Id = 7,
                FirstName = "Драма / Триллер",
                MiddleName = "Кристофер Нолан",
                LastName = "Одиссея",
                BirthDate = new DateTime(2026, 7, 17),
                Department = "Зал №2 (VIP Lounge)",
                Position = "70mm Film",
                EmploymentDate = new DateTime(2026, 10, 15),
                DismissalDate = new DateTime(2026, 11, 28),
                Salary = 2400m,
                Email = "16+"
            });

            MapperInitialization.PreRegister();
        }

        public IEnumerable<CardDto> GetAll()
        {
            return _cards.Select(c => c.Clone()).ToList();
        }

        public int Save(CardDto card)
        {
            if (card.Id == 0)
            {
                var newCard = card.Clone();
                var id = NextId++;
                newCard.Id = id;
                _cards.Add(newCard);
                return id;
            }

            var index = _cards.FindIndex(c => c.Id == card.Id);
            if (index < 0)
            {
                return -1;
            }

            _cards[index] = card.Clone();
            return card.Id;
        }

        public bool Delete(int cardId)
        {
            var index = _cards.FindIndex(c => c.Id == cardId);
            if (index < 0)
            {
                return false;
            }

            _cards.RemoveAt(index);
            return true;
        }

        internal void ReplaceAll(IEnumerable<CardDto> newCollection)
        {
            _cards.Clear();
            _cards.AddRange(newCollection);
            NextId = _cards.Max(c => c.Id) + 1;
        }

        internal void ReplaceAll(IEnumerable<CardDto> newCollection, int nextId)
        {
            _cards.Clear();
            _cards.AddRange(newCollection);
            NextId = nextId;
        }
    }
}

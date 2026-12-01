using CardFile.Common.Infrastructure;
using System;

namespace CardFile.Wpf.ViewModels
{
    public class CardViewModel : ViewModelBase
    {
        public int Id { get; set; }

        // FirstName -> Жанр
        public string FirstName { get; set; }

        // MiddleName -> Режиссёр
        public string MiddleName { get; set; }

        // LastName -> Название фильма
        public string LastName { get; set; }

        public string MovieTitle => LastName;

        public string GenreAndDirector => string.IsNullOrWhiteSpace(MiddleName)
            ? FirstName
            : $"{FirstName} • Реж. {MiddleName}";

        // BirthDate -> Мировая премьера
        public DateTime BirthDate { get; set; }

        public string BirthDateText => BirthDate.ToShortDateString();

        // Department -> Кинотеатр / Зал
        public string Department { get; set; }

        // Position -> Формат показа (IMAX, 3D, 2D)
        public string Position { get; set; }

        // EmploymentDate -> Начало проката
        public DateTime EmploymentDate { get; set; }

        public string EmploymentDateText => EmploymentDate.ToShortDateString();

        // DismissalDate -> Окончание проката
        public DateTime? DismissalDate { get; set; }

        public string DismissalDateText => DismissalDate?.ToShortDateString() ?? "Идёт сейчас";

        // Salary -> Цена билета
        public decimal Salary { get; set; }

        public string SalaryText => $"{Salary:N0} ₽";

        // Email -> Возрастной рейтинг (0+, 12+, 16+, 18+)
        public string Email { get; set; }

        public string AgeRating => string.IsNullOrWhiteSpace(Email) ? "12+" : Email;

        public bool IsWorkingTillNow { get; set; }

        public string StatusText => IsWorkingTillNow ? "В прокате" : "Завершён";

        public bool IsDismissalDateEnabled => !IsWorkingTillNow;

        public void IsWorkingTillNowChecked()
        {
            DismissalDate = null;
            OnPropertyChanged(nameof(DismissalDate));
            OnPropertyChanged(nameof(DismissalDateText));
            OnPropertyChanged(nameof(IsDismissalDateEnabled));
            OnPropertyChanged(nameof(StatusText));
        }

        public void IsWorkingTillNowUnchecked()
        {
            DismissalDate = DateTime.Today;
            OnPropertyChanged(nameof(DismissalDate));
            OnPropertyChanged(nameof(DismissalDateText));
            OnPropertyChanged(nameof(IsDismissalDateEnabled));
            OnPropertyChanged(nameof(StatusText));
        }

        public void LoadViewModel(CardViewModel model)
        {
            Mapping.Mapper.Map(model, this);
            IsWorkingTillNow = !model.DismissalDate.HasValue;
            UpdateAll();
        }

        public void UpdateAll()
        {
            OnPropertyChanged(nameof(Id));
            OnPropertyChanged(nameof(FirstName));
            OnPropertyChanged(nameof(MiddleName));
            OnPropertyChanged(nameof(LastName));
            OnPropertyChanged(nameof(MovieTitle));
            OnPropertyChanged(nameof(GenreAndDirector));
            OnPropertyChanged(nameof(BirthDate));
            OnPropertyChanged(nameof(BirthDateText));
            OnPropertyChanged(nameof(Department));
            OnPropertyChanged(nameof(Position));
            OnPropertyChanged(nameof(EmploymentDate));
            OnPropertyChanged(nameof(EmploymentDateText));
            OnPropertyChanged(nameof(DismissalDate));
            OnPropertyChanged(nameof(DismissalDateText));
            OnPropertyChanged(nameof(Salary));
            OnPropertyChanged(nameof(SalaryText));
            OnPropertyChanged(nameof(IsWorkingTillNow));
            OnPropertyChanged(nameof(IsDismissalDateEnabled));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(AgeRating));
        }
    }
}

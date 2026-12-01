using CardFile.Business.Models;
using CardFile.Business.Services;
using CardFile.Common.Infrastructure;
using CardFile.Wpf.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace CardFile.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly CardFileService _service = new CardFileService();
        private readonly List<CardViewModel> _allCards = new List<CardViewModel>();

        private string _searchText = "";
        private int _statusFilterIndex = 0;

        public ObservableCollection<CardViewModel> Cards { get; } = new ObservableCollection<CardViewModel>();

        public CardViewModel SelectedCard { get; set; }

        public bool IsEditButtonEnabled => SelectedCard != null;

        public bool IsDeleteButtonEnabled => SelectedCard != null;

        public string FileName { get; private set; }

        public string WindowTitle => string.IsNullOrEmpty(FileName)
            ? "Киноафиша — Расписание сеансов"
            : $"Киноафиша: {Path.GetFileName(FileName)}";

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                ApplyFilter();
            }
        }

        public int StatusFilterIndex
        {
            get => _statusFilterIndex;
            set
            {
                _statusFilterIndex = value;
                OnPropertyChanged(nameof(StatusFilterIndex));
                ApplyFilter();
            }
        }

        public int TotalMoviesCount => _allCards.Count;
        public int ActiveMoviesCount => _allCards.Count(c => c.IsWorkingTillNow);
        public string AverageTicketPrice => _allCards.Count > 0
            ? $"{_allCards.Average(c => c.Salary):N0} ₽"
            : "0 ₽";

        public MainWindowViewModel()
        {
            MapperInitialization.PreRegister();
        }

        public void WindowLoaded()
        {
            LoadAllData();
        }

        public void Initialized()
        {
            Mapping.Initialize();
        }

        public CardViewModel GetSelectedCard()
        {
            return SelectedCard;
        }

        public CardViewModel GetNewCard()
        {
            return new CardViewModel
            {
                BirthDate = DateTime.Today,
                EmploymentDate = DateTime.Today,
                IsWorkingTillNow = true,
                Position = "IMAX 3D",
                Department = "Зал №1 (Премьерный)",
                Email = "12+",
                Salary = 550
            };
        }

        public void SaveEditedCard(CardViewModel card)
        {
            var index = _allCards.FindIndex(c => c.Id == card.Id);
            if (index < 0)
            {
                throw new Exception("Фильм с таким Id не существует");
            }

            var id = _service.Save(ToBusiness(card));
            if (id < 0)
            {
                _allCards.RemoveAt(index);
            }
            else
            {
                _allCards[index].LoadViewModel(card);
            }

            ApplyFilter();
            NotifyStats();
        }

        public void SaveNewCard(CardViewModel card)
        {
            var newCard = new CardViewModel();
            newCard.LoadViewModel(card);

            var id = _service.Save(ToBusiness(card));
            if (id < 0)
            {
                return;
            }

            newCard.Id = id;
            _allCards.Add(newCard);
            ApplyFilter();
            NotifyStats();
        }

        public void SelectionChanged()
        {
            OnPropertyChanged(nameof(IsDeleteButtonEnabled));
            OnPropertyChanged(nameof(IsEditButtonEnabled));
        }

        private void LoadAllData()
        {
            var cards = _service.GetAll();
            _allCards.Clear();
            foreach (var card in cards)
            {
                var vm = ToViewModel(card);
                vm.IsWorkingTillNow = !vm.DismissalDate.HasValue;
                _allCards.Add(vm);
            }
            ApplyFilter();
            NotifyStats();
        }

        private void ApplyFilter()
        {
            IEnumerable<CardViewModel> query = _allCards;

            if (_statusFilterIndex == 1)
            {
                query = query.Where(c => c.IsWorkingTillNow);
            }
            else if (_statusFilterIndex == 2)
            {
                query = query.Where(c => !c.IsWorkingTillNow);
            }

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                string term = _searchText.Trim().ToLowerInvariant();
                query = query.Where(c =>
                    (c.LastName != null && c.LastName.ToLowerInvariant().Contains(term)) ||
                    (c.FirstName != null && c.FirstName.ToLowerInvariant().Contains(term)) ||
                    (c.MiddleName != null && c.MiddleName.ToLowerInvariant().Contains(term)) ||
                    (c.Department != null && c.Department.ToLowerInvariant().Contains(term)) ||
                    (c.Position != null && c.Position.ToLowerInvariant().Contains(term)));
            }

            Cards.Clear();
            foreach (var item in query)
            {
                Cards.Add(item);
            }
        }

        private void NotifyStats()
        {
            OnPropertyChanged(nameof(TotalMoviesCount));
            OnPropertyChanged(nameof(ActiveMoviesCount));
            OnPropertyChanged(nameof(AverageTicketPrice));
        }

        public void DeleteSelectedCard()
        {
            if (SelectedCard == null) return;

            _service.Delete(SelectedCard.Id);
            var index = _allCards.FindIndex(c => c.Id == SelectedCard.Id);
            if (index >= 0)
            {
                _allCards.RemoveAt(index);
            }

            SelectedCard = null;
            OnPropertyChanged(nameof(SelectedCard));
            SelectionChanged();
            ApplyFilter();
            NotifyStats();
        }

        public void SaveToFile(string fileName)
        {
            _service.SaveToFile(fileName);
            FileName = fileName;
            OnPropertyChanged(nameof(WindowTitle));
        }

        public void OpenFromFile(string fileName)
        {
            _service.OpenFromFile(fileName);
            LoadAllData();
            FileName = fileName;
            OnPropertyChanged(nameof(WindowTitle));
        }

        public void SaveToFile()
        {
            try
            {
                _service.SaveToFile(FileName);
            }
            catch (Exception)
            {
                FileName = null;
                throw;
            }
        }

        private CardViewModel ToViewModel(Card card)
        {
            return Mapping.Mapper.Map<CardViewModel>(card);
        }

        private Card ToBusiness(CardViewModel card)
        {
            return Mapping.Mapper.Map<Card>(card);
        }
    }
}

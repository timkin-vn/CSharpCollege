using CardFile.Common.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardFile.Wpf.ViewModels
{
    public class CardViewModel : ViewModelBase
    {
        /// <summary>
        /// Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get; set; }

        public string InventoryNumber { get; set; }
        public string DeviceType { get; set; }
        public string Manufacturer { get; set; }
        public string DeviceModel { get; set; }
        public string SerialNumber { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool UnderWarranty { get; set; }

        /// <summary>
        /// Отчество
        /// </summary>
        public string MiddleName { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName { get; set; }

        public string Fio => $"{LastName} {FirstName} {MiddleName}";

        /// <summary>
        /// Дата рождения
        /// </summary>
        public DateTime BirthDate { get; set; }

        public string BirthDateText => BirthDate.ToShortDateString();

        /// <summary>
        /// Подразделение
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Должность
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Дата трудоустройства
        /// </summary>
        public DateTime PurchaseDate { get; set; }

        public string PurchaseDateText => PurchaseDate.ToShortDateString();

        /// <summary>
        /// Дата увольнения
        /// </summary>
        public DateTime? RetirementDate { get; set; }

        public string RetirementDateText => RetirementDate?.ToShortDateString() ?? "-";

        /// <summary>
        /// Оклад
        /// </summary>
        public decimal Cost { get; set; }

        public string CostText => Cost.ToString("c");

        public bool IsInService { get; set; }

        public bool IsRetirementDateEnabled => !IsInService;

        public void IsInServiceChecked()
        {
            RetirementDate = null;

            OnPropertyChanged(nameof(RetirementDate));
            OnPropertyChanged(nameof(IsRetirementDateEnabled));
        }

        public void IsInServiceUnchecked()
        {
            RetirementDate = DateTime.Today;

            OnPropertyChanged(nameof(RetirementDate));
            OnPropertyChanged(nameof(IsRetirementDateEnabled));
        }

        public void LoadViewModel(CardViewModel card)
        {
            Mapping.Mapper.Map(card, this);
            //Id = card.Id;
            //FirstName = card.FirstName;
            //MiddleName = card.MiddleName;
            //LastName = card.LastName;
            //BirthDate = card.BirthDate;
            //Department = card.Department;
            //Position = card.Position;
            //PurchaseDate = card.PurchaseDate;
            //RetirementDate = card.RetirementDate;
            //Cost = card.Cost;

            IsInService = !card.RetirementDate.HasValue;
            UpdateAll();
        }

        private void UpdateAll()
        {
            OnPropertyChanged(nameof(Id));
            OnPropertyChanged(nameof(InventoryNumber));
            OnPropertyChanged(nameof(DeviceType));
            OnPropertyChanged(nameof(Manufacturer));
            OnPropertyChanged(nameof(DeviceModel));
            OnPropertyChanged(nameof(SerialNumber));
            OnPropertyChanged(nameof(Condition));
            OnPropertyChanged(nameof(Location));
            OnPropertyChanged(nameof(UnderWarranty));
            OnPropertyChanged(nameof(FirstName));
            OnPropertyChanged(nameof(MiddleName));
            OnPropertyChanged(nameof(LastName));
            OnPropertyChanged(nameof(Fio));
            OnPropertyChanged(nameof(BirthDate));
            OnPropertyChanged(nameof(Department));
            OnPropertyChanged(nameof(Position));
            OnPropertyChanged(nameof(PurchaseDate));
            OnPropertyChanged(nameof(RetirementDate));
            OnPropertyChanged(nameof(Cost));
            OnPropertyChanged(nameof(IsInService));
            OnPropertyChanged(nameof(IsRetirementDateEnabled));
        }
    }
}

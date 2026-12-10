using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CardFile.DataStore.FileDataAccess.Entities
{
    public class XmlCard
    {
        /// <summary>
        /// Id
        /// </summary>
        [XmlAttribute("Id")]
        public int Id { get; set; }

        /// <summary>
        /// Имя
        /// </summary>
        [XmlAttribute("FirstName")]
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
        [XmlAttribute("MiddleName")]
        public string MiddleName { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        [XmlAttribute("LastName")]
        public string LastName { get; set; }

        /// <summary>
        /// Дата рождения
        /// </summary>
        [XmlIgnore]
        public DateTime BirthDate { get; set; }

        [XmlAttribute("BirthDate")]
        public string BirthDateText
        {
            get => BirthDate.ToShortDateString();
            set => BirthDate = DateTime.Parse(value);
        }

        /// <summary>
        /// Подразделение
        /// </summary>
        [XmlAttribute("Department")]
        public string Department { get; set; }

        /// <summary>
        /// Должность
        /// </summary>
        [XmlAttribute("Position")]
        public string Position { get; set; }

        /// <summary>
        /// Дата трудоустройства
        /// </summary>
        [XmlIgnore]
        public DateTime PurchaseDate { get; set; }

        [XmlAttribute("EmploymentDate")]
        public string PurchaseDateText
        {
            get => PurchaseDate.ToShortDateString();
            set => PurchaseDate = DateTime.Parse(value);
        }

        /// <summary>
        /// Дата увольнения
        /// </summary>
        [XmlIgnore]
        public DateTime? RetirementDate { get; set; }

        [XmlAttribute("DismissalDate")]
        public string RetirementDateText
        {
            get => RetirementDate?.ToShortDateString() ?? "-";
            set => RetirementDate = (value == "-") ? (DateTime?)null : DateTime.Parse(value);
        }

        /// <summary>
        /// Оклад
        /// </summary>
        [XmlAttribute("Salary")]
        public decimal Cost { get; set; }
    }
}

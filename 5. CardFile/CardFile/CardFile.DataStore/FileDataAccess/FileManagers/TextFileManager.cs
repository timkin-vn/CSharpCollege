using CardFile.DataStore.DataCollection;
using CardFile.DataStore.Dtos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardFile.DataStore.FileDataAccess.FileManagers
{
    public class TextFileManager : IFileManager
    {
        public void OpenFromFile(string fileName, CardCollection collection)
        {
            using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                using (var reader = new StreamReader(fs))
                {
                    var records = new List<CardDto>();

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (string.IsNullOrEmpty(line))
                        {
                            continue;
                        }

                        var lineParts = line.Split(';');
                        if (lineParts.Length != 10 && lineParts.Length != 18)
                        {
                            throw new Exception($"В строке файла {fileName} неверное количество полей");
                        }

                        var newCard = new CardDto();

                        if (int.TryParse(lineParts[0], out var id))
                        {
                            newCard.Id = id;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение Id");
                        }

                        newCard.FirstName = lineParts[1];
                        newCard.MiddleName = lineParts[2];
                        newCard.LastName = lineParts[3];

                        if (DateTime.TryParse(lineParts[4], out var birthDate))
                        {
                            newCard.BirthDate = birthDate;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение BirthDate");
                        }

                        newCard.Department = lineParts[5];
                        newCard.Position = lineParts[6];

                        if (DateTime.TryParse(lineParts[7], out var employmentDate))
                        {
                            newCard.PurchaseDate = employmentDate;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение PurchaseDate");
                        }

                        if (lineParts[8] == "-")
                        {
                            newCard.RetirementDate = null;
                        }
                        else if (DateTime.TryParse(lineParts[8], out var dismissalDate))
                        {
                            newCard.RetirementDate = dismissalDate;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение RetirementDate");
                        }

                        if (decimal.TryParse(lineParts[9], out var salary))
                        {
                            newCard.Cost = salary;
                        }
                        else
                        {
                            throw new Exception($"В строке файла {fileName} неверное значение Cost");
                        }

                        if (lineParts.Length == 18)
                        {
                            newCard.InventoryNumber = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[10]));
                            newCard.DeviceType = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[11]));
                            newCard.Manufacturer = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[12]));
                            newCard.DeviceModel = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[13]));
                            newCard.SerialNumber = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[14]));
                            newCard.Condition = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[15]));
                            newCard.Location = Encoding.UTF8.GetString(Convert.FromBase64String(lineParts[16]));
                            newCard.UnderWarranty = bool.Parse(lineParts[17]);
                        }
                        records.Add(newCard);
                    }

                    collection.ReplaceAll(records);
                }
            }
        }

        public void SaveToFile(string fileName, CardCollection collection)
        {
            using (var fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                using (var writer = new StreamWriter(fs))
                {
                    foreach (var item in collection.GetAll())
                    {
                        writer.WriteLine($"{item.Id};{item.FirstName};{item.MiddleName};{item.LastName};" +
                            $"{item.BirthDate.ToShortDateString()};{item.Department};{item.Position};" +
                            $"{item.PurchaseDate.ToShortDateString()};{item.RetirementDate?.ToShortDateString() ?? "-"};" +
                            $"{item.Cost};" + string.Join(";", new[]
                            {
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.InventoryNumber ?? "")),
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.DeviceType ?? "")),
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.Manufacturer ?? "")),
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.DeviceModel ?? "")),
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.SerialNumber ?? "")),
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.Condition ?? "")),
                                Convert.ToBase64String(Encoding.UTF8.GetBytes(item.Location ?? "")),
                                item.UnderWarranty.ToString(),
                            }));
                    }
                }
            }
        }
    }
}

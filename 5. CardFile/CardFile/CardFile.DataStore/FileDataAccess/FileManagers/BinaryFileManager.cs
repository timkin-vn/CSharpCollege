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
    public class BinaryFileManager : IFileManager
    {
        public void OpenFromFile(string fileName, CardCollection collection)
        {
            using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                using (var reader = new BinaryReader(fs))
                {
                    var records = new List<CardDto>();
                    var equipmentFormat = fs.Length >= sizeof(int) && reader.ReadInt32() == -1;
                    if (!equipmentFormat) fs.Position = 0;

                    try
                    {
                        while (reader.BaseStream.Position < reader.BaseStream.Length)
                        {
                            var newCard = new CardDto();

                            newCard.Id = reader.ReadInt32();
                            newCard.FirstName = reader.ReadString();
                            newCard.MiddleName = reader.ReadString();
                            newCard.LastName = reader.ReadString();

                            var ticks = reader.ReadInt64();
                            newCard.BirthDate = new DateTime(ticks);

                            newCard.Department = reader.ReadString();
                            newCard.Position = reader.ReadString();

                            ticks = reader.ReadInt64();
                            newCard.PurchaseDate = new DateTime(ticks);

                            var isDismissalDatePresent = reader.ReadBoolean();
                            if (isDismissalDatePresent)
                            {
                                ticks = reader.ReadInt64();
                                newCard.RetirementDate = new DateTime(ticks);
                            }
                            else
                            {
                                newCard.RetirementDate = null;
                            }

                            newCard.Cost = reader.ReadDecimal();

                            if (equipmentFormat)
                            {
                                newCard.InventoryNumber = reader.ReadString();
                                newCard.DeviceType = reader.ReadString();
                                newCard.Manufacturer = reader.ReadString();
                                newCard.DeviceModel = reader.ReadString();
                                newCard.SerialNumber = reader.ReadString();
                                newCard.Condition = reader.ReadString();
                                newCard.Location = reader.ReadString();
                                newCard.UnderWarranty = reader.ReadBoolean();
                            }
                            records.Add(newCard);
                        }
                    }
                    catch
                    {
                        throw new Exception($"Неверные данные в файле {fileName}");
                    }

                    collection.ReplaceAll(records);
                }
            }
        }

        public void SaveToFile(string fileName, CardCollection collection)
        {
            using (var fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                using (var writer = new BinaryWriter(fs))
                {
                    writer.Write(-1);
                    foreach (var item in collection.GetAll())
                    {
                        writer.Write(item.Id);
                        writer.Write(item.FirstName ?? "");
                        writer.Write(item.MiddleName ?? "");
                        writer.Write(item.LastName ?? "");
                        writer.Write(item.BirthDate.Ticks);
                        writer.Write(item.Department ?? "");
                        writer.Write(item.Position ?? "");
                        writer.Write(item.PurchaseDate.Ticks);

                        writer.Write(item.RetirementDate.HasValue);
                        if (item.RetirementDate.HasValue)
                        {
                            writer.Write(item.RetirementDate.Value.Ticks);
                        }

                        writer.Write(item.Cost);
                        writer.Write(item.InventoryNumber ?? "");
                        writer.Write(item.DeviceType ?? "");
                        writer.Write(item.Manufacturer ?? "");
                        writer.Write(item.DeviceModel ?? "");
                        writer.Write(item.SerialNumber ?? "");
                        writer.Write(item.Condition ?? "");
                        writer.Write(item.Location ?? "");
                        writer.Write(item.UnderWarranty);
                    }
                }
            }
        }
    }
}

namespace Marketplace.Common.Contracts.Services;

public interface IFileStorageService
{
    /// <summary>Копирует изображение в папку Uploads/{subfolder} и возвращает относительный путь.</summary>
    string SaveImage(string sourcePath, string subfolder);

    string GetFullPath(string relativePath);

    void Delete(string relativePath);
}

using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;

namespace Marketplace.Business.Services;

public class FileStorageService : IFileStorageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly string _root = Path.Combine(AppContext.BaseDirectory, "Uploads");

    public string SaveImage(string sourcePath, string subfolder)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
        {
            throw new ServiceValidationException("Файл изображения не найден.");
        }

        var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new ServiceValidationException("Допустимые форматы изображений: JPG, PNG, WEBP, GIF.");
        }

        if (new FileInfo(sourcePath).Length > MaxFileSizeBytes)
        {
            throw new ServiceValidationException("Размер изображения не должен превышать 5 МБ.");
        }

        var relativePath = Path.Combine(subfolder, $"{Guid.NewGuid():N}{extension}");
        var fullPath = Path.Combine(_root, relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.Copy(sourcePath, fullPath);

        return relativePath.Replace('\\', '/');
    }

    public string GetFullPath(string relativePath)
    {
        return Path.Combine(_root, relativePath.Replace('/', Path.DirectorySeparatorChar));
    }

    public void Delete(string relativePath)
    {
        var fullPath = GetFullPath(relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}

using System;
using System.IO;
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Interfaces;
using UTB.Nemocnice.Domain.Storage;

namespace UTB.Nemocnice.Infrastructure.Storage
{
    public class FileStorage : IFileStorage
    {
        private readonly string _rootPath;

        public FileStorage(string rootPath)
        {
            _rootPath = rootPath;
        }

        public async Task<string> SaveFileAsync(IFile file, string folderName)
        {
            string normalizedFolder = folderName.Trim('/', '\\');
            string targetDirectory = Path.Combine(_rootPath, normalizedFolder);

            if (!Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }

            string extension = Path.GetExtension(file.FileName);
            string randomFileName = Path.ChangeExtension(Path.GetRandomFileName(), extension);
            string fullFilePath = Path.Combine(targetDirectory, randomFileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{normalizedFolder.Replace('\\', '/')}/{randomFileName}";
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            string cleanRelativePath = relativePath.TrimStart('/', '\\')
                .Replace('/', Path.DirectorySeparatorChar);
            string fullFilePath = Path.Combine(_rootPath, cleanRelativePath);

            if (File.Exists(fullFilePath))
            {
                File.Delete(fullFilePath);
            }
        }
    }
}
using System.Threading.Tasks;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Domain.Storage
{
    public interface IFileStorage
    {
        Task<string> SaveFileAsync(IFile file, string folderName);
        void DeleteFile(string? relativePath);
    }
}
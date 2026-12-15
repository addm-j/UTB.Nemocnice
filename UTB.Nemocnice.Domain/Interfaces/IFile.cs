using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace UTB.Nemocnice.Domain.Interfaces
{
    public interface IFile
    {
        string FileName { get; }
        string ContentType { get; }
        long Length { get; }
        Stream OpenReadStream();
        void CopyTo(Stream target);
        Task CopyToAsync(Stream target, CancellationToken cancellationToken = default);
    }
}
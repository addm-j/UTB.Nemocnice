using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Web.File.Adapters
{
    public class FormFileAdapter : IFile
    {
        private readonly IFormFile _formFile;

        public FormFileAdapter(IFormFile formFile)
        {
            _formFile = formFile;
        }

        public string FileName => _formFile.FileName;
        public string ContentType => _formFile.ContentType;
        public long Length => _formFile.Length;

        public Stream OpenReadStream() => _formFile.OpenReadStream();

        public void CopyTo(Stream target) => _formFile.CopyTo(target);

        public Task CopyToAsync(Stream target, CancellationToken cancellationToken = default)
            => _formFile.CopyToAsync(target, cancellationToken);
    }
}
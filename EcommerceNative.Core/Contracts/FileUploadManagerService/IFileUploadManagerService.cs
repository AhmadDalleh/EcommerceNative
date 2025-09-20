using EcommerceNative.Core.Contracts.FileUploadManagerService.Dto;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Content;
using Volo.Abp.DependencyInjection;

namespace EcommerceNative.Core.Contracts.FileUploadManagerService
{
    public interface IFileUploadManagerService : ITransientDependency
    {
        public Task DeleteFile(string? filePath);
        public Task<FileUploadDto> CreateFileAsync(IFormFile file, string filePath, bool IsForUser, bool compressImageNeeded);
        public Task<FileUploadDto> UpdateFileAsync(IFormFile file, string? oldFilePath, string fileFolderPath, bool IsForUser, bool compressImageNeeded);
        public Task<IRemoteStreamContent> DownloadFile(string fileFolderPath, string fileUrl, string fileName);
    }
}

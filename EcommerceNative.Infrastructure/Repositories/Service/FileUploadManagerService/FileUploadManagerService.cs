using EcommerceNative.Core.Contracts.FileUploadManagerService;
using EcommerceNative.Core.Contracts.FileUploadManagerService.Dto;
using ImageMagick;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Content;
using Volo.Abp.DependencyInjection;

namespace EcommerceNative.Infrastructure.Repositories.Service.FileUploadManagerService
{
    
    [Dependency(ServiceLifetime.Transient, ReplaceServices = true)]
    [ExposeServices(typeof(IFileUploadManagerService))]
    public class FileUploadManagerService : Core.Contracts.FileUploadManagerService.IFileUploadManagerService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IHostingEnvironment hostingEnvironment;

        public FileUploadManagerService(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.hostingEnvironment = hostingEnvironment;
        }

        public async Task<FileUploadDto> CreateFileAsync(IFormFile file, string fileFolderPath, bool IsForUser, bool compressImageNeeded = true)
        {
            return await UploadProccess(file, null, IsForUser, fileFolderPath, compressImageNeeded);
        }

        //-----------------------------Task To Delete File-------------------------------//
        public async Task DeleteFile(string filePath)
        {
            if (filePath != null && filePath != "")
            {
                var host = "https://" + httpContextAccessor.HttpContext.Request.Host.Value;
                var oldFilePath = filePath.Remove(0, host.Length);
                var oldActualFilePath = hostingEnvironment.ContentRootPath + oldFilePath;
                if (File.Exists(oldActualFilePath))
                {
                    File.Delete(oldActualFilePath);

                }
            }

        }
        //----------------------------It Will Delete Old File And Replace It with New One//
        public async Task<FileUploadDto> UpdateFileAsync(IFormFile file, string? oldFilePath, string fileFolderPath, bool IsForUser, bool compressImageNeeded = true)
        {
            return await UploadProccess(file, oldFilePath, IsForUser, fileFolderPath, compressImageNeeded);
        }
        //---------------------------A Private Task To Save File To Wwwroot--------------//
        private async Task SaveFile(string filePath, IFormFile file, string fileType, bool compressImageNeeded)
        {
            switch (fileType)
            {
                case string Type when fileType.Contains("image"):
                    await CopyCreateFileToStream(filePath, file);
                    if (compressImageNeeded) { await CompressImageFile(filePath, false, 100, 826, 4450); }
                    ;
                    break;
                case string Type when fileType.Contains("video"):
                    await CopyCreateFileToStream(filePath, file);
                    //await CompressFile(filePath, true, 100, 2000, 1000);
                    break;
                default:
                    await CopyCreateFileToStream(filePath, file);
                    break;
            }
        }
        //-----------------------------File Proccess Upload Proccess---------------------//
        private async Task<FileUploadDto> UploadProccess(IFormFile file, string? oldFilePath, bool IsForUser, string fileFolderPath, bool compressImageNeeded)
        {
            var host = "https://" + httpContextAccessor.HttpContext.Request.Host.Value;
            var folderPath = Path.Combine(hostingEnvironment.ContentRootPath, fileFolderPath);
            var UniqueFileGuid = Guid.NewGuid();
            if (file != null)
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                //var fileName = Guid.NewGuid() + file.FileName;
                var fileName = IsForUser ? file.FileName : UniqueFileGuid + file.FileName;

                var fileContentType = file.ContentType;
                if (compressImageNeeded && fileContentType.Contains("image"))
                {
                    fileName = Path.GetFileNameWithoutExtension(fileName) + ".webp";
                    fileContentType = "image/webp";
                }

                var newFilePath = IsForUser ? Path.Combine(folderPath, UniqueFileGuid + fileName) : Path.Combine(folderPath, fileName);
                if (oldFilePath != null && oldFilePath != "")
                {
                    await DeleteFile(oldFilePath);
                }
                await SaveFile(newFilePath, file, fileContentType, compressImageNeeded);
                var newFileUrl = IsForUser ? Path.Combine(host, fileFolderPath, UniqueFileGuid + fileName).Replace("\\", "//") : Path.Combine(host, fileFolderPath, fileName).Replace("\\", "//");
                var CreatedFile = new FileUploadDto
                {
                    FileUrl = newFileUrl,
                    FileName = fileName,
                    ContentType = fileContentType,
                    Length = file.Length,
                    UnitSize = GetAttachmentUnitSize(file.Length)
                };
                return CreatedFile;
            }
            else
            {
                throw new UserFriendlyException("The File Is Not Valid");
            }
        }

        //-----------------------------It Will Compress Existing Image File--------------// 
        private async Task CompressImageFile(string filePath, bool? isVideoFile, int quality, int? MaxWidth, int? MaxHeight)
        {

            if (isVideoFile == false)
            {
                using var image = new MagickImage(filePath);
                // Convert to WebP format
                image.Format = MagickFormat.WebP;

                if (MaxWidth > 0 && MaxHeight > 0)
                {
                    // Resize the image
                    image.Resize((uint)MaxWidth, (uint)MaxHeight);

                    // Set the quality
                    if (quality < 0) quality = 0;
                    if (quality > 100) quality = 100;
                    image.Quality = (uint)quality;
                }

                // Save the converted image
                image.Write(filePath);
            }
        }
        //-----------------------------Download File From Server -----------------------//
        public async Task<IRemoteStreamContent> DownloadFile(string fileFolderPath, string fileUrl, string fileName)
        {
            var host = "https://" + httpContextAccessor.HttpContext.Request.Host.Value;
            var FilePath = fileUrl.Remove(0, host.Length);
            var ActualFilePath = hostingEnvironment.ContentRootPath + FilePath;

            //if (!File.Exists(ActualFilePath))
            //{
            //    return null;
            //}

            var fs = new FileStream(ActualFilePath, FileMode.OpenOrCreate);
            return await Task.FromResult(
                (IRemoteStreamContent)new RemoteStreamContent(fs, ActualFilePath)
            );
            //if (fileUrl !=null && fileUrl != "")
            //{
            //    string host = httpContextAccessor.HttpContext.Request.Host.Value;
            //    string filePath = fileUrl.Replace(host, hostingEnvironment.WebRootPath);
            //    return new FileStreamResult(await CopyOpenFileStream(filePath), GetContentType(filePath))
            //    {
            //        FileDownloadName = fileName
            //    };
            //}
            //else
            //{
            //    throw new Abp.Domain.Entities.EntityNotFoundException("There Is No File Was Found");
            //}

        }

        //-----------------------------Get File Content Type--------------------------//
        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(path, out contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }
        //-----------------------------Copy Create File Stream-------------------------------//
        private async Task CopyCreateFileToStream(string filePath, IFormFile file)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);

            }
        }
        //-----------------------------Copy Open File Stream---------------------------------//
        private async Task<MemoryStream> CopyOpenFileStream(string filePath)
        {
            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return memory;
        }

        private string GetAttachmentUnitSize(long LengthFile)
        {
            const long KB = 1024;
            const long MB = KB * 1024;
            const long GB = MB * 1024;
            const long TB = GB * 1024;
            return LengthFile switch
            {
                < KB => $"{LengthFile} Bytes",
                < MB => $"{LengthFile / (double)KB:F2} KB",
                < GB => $"{LengthFile / (double)MB:F2} MB",
                < TB => $"{LengthFile / (double)GB:F2} GB",
                _ => $"{LengthFile / (double)TB:F2} TB"
            };
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.FileUploadManagerService.Dto
{
    public class FileUploadDto
    {
        public string? FileName { set; get; }
        public string? FileUrl { set; get; }
        public long? Length { set; get; }
        public string? UnitSize { set; get; }
        public string? ContentType { set; get; }
    }
}

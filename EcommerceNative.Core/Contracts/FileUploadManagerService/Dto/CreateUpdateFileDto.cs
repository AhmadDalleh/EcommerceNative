using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Contracts.FileUploadManagerService.Dto
{
    public class CreateUpdateFileDto
    {
        public IFormFile file { set; get; }

    }
}

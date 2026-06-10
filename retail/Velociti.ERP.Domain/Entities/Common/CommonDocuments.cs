using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Retail.ERP.Domain.Entities.Common
{
    public class CommonDocuments
    {
        public List<IFormFile> Files { get; set; }
        public int companyId { get; set; }
    }
}

using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Sales
{
    public class PriceList
    {
        public int Id { get; set; }
        public int? PriceListId { get; set; }
        public int? ProductId { get; set; }
        public decimal? Price { get; set; }
        public decimal? Provision { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int CompanyId { get; set; }
        public IFormFile UploadedFile { get; set; }
    }
}

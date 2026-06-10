using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class WarehousePallet
    {
        public int WarehousePalletId { get; set; }
        public int? CompanyId { get; set; }
        public string WarehousePalletCode { get; set; }
        public string WarehousePalletDescription { get; set; }
        public int? SequenceNumber { get; set; }
        public bool? IsBarcodePrinted { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

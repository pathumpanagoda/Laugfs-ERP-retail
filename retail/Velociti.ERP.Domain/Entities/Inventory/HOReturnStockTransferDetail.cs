using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class HOReturnStockTransferDetail
    {
        public int HOReturnStockTransferDetailId { get; set; }
        public int? HORetrunStockTransferLineId { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

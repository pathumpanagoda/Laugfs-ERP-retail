using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockAllocation
    {
        public int StockAllocationId { get; set; }
        public int? CompanyId { get; set; }
        public int? WarehouseId { get; set; }
        public int? WarehouseProductId { get; set; }
        public int? ProductId { get; set; }
        public int? TxnLineId { get; set; }
        public byte? DocTypeEnum { get; set; }
        public int? AllocatedQuantity { get; set; }
        public int? OnHandQuantity { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockTransferReceipt : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
        }

        public int StockTransferReceiptId { get; set; }
        public int? StockTransferId { get; set; }
        public string RefDocNumber { get; set; }  
        public int? CompanyId { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime? PostDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? FromWarehouseId { get; set; }
        public string FromWarehouseName { get; set; }  
        public int? ToWarehouseId { get; set; }
        public string ToWarehouseName { get; set; }  
        public string VehicleDetails { get; set; }
        public string Remarks { get; set; }
        public int? DepartmentId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<StockTransferReceiptLine> StockTransferReceiptLines { get; set; }

    }
}

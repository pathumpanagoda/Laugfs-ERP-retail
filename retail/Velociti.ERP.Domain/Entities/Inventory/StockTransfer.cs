using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
   public class StockTransfer : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Converted = 3,
            Cancelled = 4
        }

        public enum Type
        {
            Normal = 1,
            FIFO = 2
        }

        public int StockTransferId { get; set; }
        public int? CompanyId { get; set; }
        [StringLength(50)]
        public string DocNumber { get; set; }

        public DateTime DocDate { get; set; }
        public string Aodnumber { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public int? FromWarehouseId { get; set; }
        public string FromWarehouseName { get; set; }
        public string ToWarehouseName { get; set; }
        public string StatusName { get; set; }
        public int? ToWarehouseId { get; set; }
        [StringLength(255)]
        public string VehicleDetails { get; set; }
        [StringLength(1000)]
        public string Remarks { get; set; }

        public DateTime? CreationDate { get; set; }
       
        public DateTime? SubmittedDate { get; set; }
       
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public IEnumerable<StockTransferLine> StockTransferLines { get; set; }
        public int? DepartmentId { get; set; }
       
    }
}

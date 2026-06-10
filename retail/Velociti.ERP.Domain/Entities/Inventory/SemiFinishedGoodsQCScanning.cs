using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class SemiFinishedGoodsQCScanning : AbstractDTO    
    {
        public enum Status
        {
            New = 1,
            Pass = 2,
            Fail = 3,
            Scrap = 4,
            Rework = 5,
            Cancelled = 6,
        }

        public int SemiFinishedGoodsQcscanningId { get; set; }
        public int? CompanyId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }  
        public string ProductName { get; set; }
        public string Barcode { get; set; }  
        public int? QcengineerUserId { get; set; }
        public string QcengineerName { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime? ProducedDate { get; set; }
        public DateTime? QcscanningExpiryDate { get; set; }
        public string ReworkAction { get; set; }
        public decimal? Weight { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public string Remarks { get; set; }
        public string ReferenceNumber { get; set; }  
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<SemiFinishedGoodsQCScanningLine> SemiFinishedGoodsQCScanningLines { get; set; }    
    }
}

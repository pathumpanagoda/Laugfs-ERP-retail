using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class BillOfOperationLineDetail
    {
        public enum Type  
        {
            Value = 1,
            Percentage = 2  
        }
        public string GeneratedId { get; set; }
        public int BillOfOperationLineDetailId { get; set; }
        public int BillOfOperationLineId { get; set; }
        public string BillOfOperationLineGeneratedId { get; set; }  
        public byte? TypeEnum { get; set; }
        public int? ProductId { get; set; }
        public string ProductCode { get; set; }  
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }  
        public int? Quantity { get; set; }
        public decimal? AllocatedPct { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}

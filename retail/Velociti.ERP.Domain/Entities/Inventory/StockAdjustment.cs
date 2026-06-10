using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class StockAdjustment : AbstractDTO  
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3,
            PendingApproval = 4,
            Approved = 5,
            Rejected = 6
        }

        public int StockAdjustmentId { get; set; }
        public int? CompanyId { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int? ReasonId { get; set; }
        public string ReasonName { get; set; }  
        public string Remarks { get; set; }
        public int? AssignedTxnWorkFlowId { get; set; }
        public int? TxnWorkFlowId { get; set; }
        public int? TxnWorkFlowLineId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<StockAdjustmentLine> StockAdjustmentLines { get; set; }
        public int? DepartmentId { get; set; }
    }
}

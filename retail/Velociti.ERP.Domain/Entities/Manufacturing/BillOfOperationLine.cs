using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class BillOfOperationLine : AbstractDTO
    {
        public string GeneratedId { get; set; }
        public int BillOfOperationLineId { get; set; }
        public int BillOfOperationId { get; set; }
        public int? SequenceNo { get; set; }
        public int? MachineId { get; set; }
        public string MachineCode { get; set; }
        public string MachineName { get; set; }
        public decimal? StandardDuration { get; set; }
        public decimal? StandardRate { get; set; }
        public decimal? LabourRate { get; set; }  
        public decimal? HandlingTime { get; set; }
        public int? SecondaryMachineId { get; set; }
        public string SecondaryMachineCode { get; set; }
        public string SecondaryMachineName { get; set; }
        public decimal? SecondaryStandardDuration { get; set; }
        public decimal? SecondaryStandardRate { get; set; }
        public decimal? SecondaryLabourRate { get; set; }
        public decimal? SecondaryHandlingTime { get; set; }
        public decimal? CumWeight { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<BillOfOperationLineDetail> BillOfOperationLineDetails { get; set; }  
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class MachineLine
    {
        public string GeneratedId { get; set; }
        public int MachineLineId { get; set; }
        public int MachineId { get; set; }
        public int? OverheadInformationId { get; set; }
        public string OverheadInformationName { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountPerUnit { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}

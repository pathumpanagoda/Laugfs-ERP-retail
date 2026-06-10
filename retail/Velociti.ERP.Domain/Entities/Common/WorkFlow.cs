using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class WorkFlow : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3
        }

        public enum TxnStatus
        {
            New = 1,
            Submitted = 2,
            Reversed = 3
        }

        public int WorkFlowId { get; set; }
        public int CompanyId { get; set; }
        public string WorkFlowNumber { get; set; }
        public byte? DocTypeEnum { get; set; }
        public string DocType { get; set; }
        public byte? DocStatusEnum { get; set; }
        public string DocStatus { get; set; }
        public int? DesignationId { get; set; }
        public string Designation { get; set; }
        public byte? StatusEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }

        public IEnumerable<WorkFlowLine> WorkFlowLines { get; set; }
    }
}

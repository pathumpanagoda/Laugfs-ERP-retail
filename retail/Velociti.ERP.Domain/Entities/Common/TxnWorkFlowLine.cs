using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class TxnWorkFlowLine
    {
        public int TxnWorkFlowLineId { get; set; }
        public int TxnWorkFlowId { get; set; }
        public int WorkFlowLineId { get; set; }
        public int SequenceNumber { get; set; }
        public int? DesignationId { get; set; }
        public string DesignationName { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public byte? CombinationEnum { get; set; }
        public string CombinationName { get; set; }
        public byte? StatusEnum { get; set; }
        public string Status { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}

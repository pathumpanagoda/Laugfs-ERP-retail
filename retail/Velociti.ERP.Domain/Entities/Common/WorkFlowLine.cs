using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class WorkFlowLine
    {
        public enum Combination
        {
            NA = 0,
            AND = 1,
            OR = 2
        }

        public string GeneratedId { get; set; }
        public int WorkFlowLineId { get; set; }
        public int WorkFlowId { get; set; }
        public int SequenceNumber { get; set; }
        public int? DesignationId { get; set; }
        public string DesignationName { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public byte? CombinationEnum { get; set; }
        public string CombinationName { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}

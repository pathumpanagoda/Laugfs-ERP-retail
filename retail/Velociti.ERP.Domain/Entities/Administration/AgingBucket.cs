using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class AgingBucket  
    {
        public enum Type  
        {
            Customer = 1,
            Supplier = 2  
        }

        public enum Status
        {
            New = 1,
            Submitted = 2,
            Cancelled = 3
        }

        public int AgingBucketId { get; set; }
        public int CompanyId { get; set; }
        public byte TypeEnum { get; set; }
        public string TypeName { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }  
        public string Description { get; set; }
        public int StartDays { get; set; }
        public int EndDays { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

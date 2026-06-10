using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class TxnWorkFlow
    {
        public enum Status
        {
            NA = 0,
            PendingApproval = 1,
            Approved = 2,
            Rejected = 3
        }
    }
}

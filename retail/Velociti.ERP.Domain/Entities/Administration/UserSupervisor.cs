using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class UserSupervisor
    {
        public int UserSupervisorId { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int SupervisorId { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

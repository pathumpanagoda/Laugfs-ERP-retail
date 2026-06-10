using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class PasswordPolicy
    {
        public int PasswordPolicyId { get; set; }
        public int? CompanyId { get; set; }
        public int? RequiredLength { get; set; }
        public int? ExpiryPeriod { get; set; }
        public int? NotificationPeriod { get; set; }
        public bool? RequireDigit { get; set; }
        public bool? RequireLowercase { get; set; }
        public bool? RequireUppercase { get; set; }
        public bool? RequireNonLetterOrDigit { get; set; }
        public int? MaxFailedAccessAttempts { get; set; }
        public int? LockoutPeriod { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

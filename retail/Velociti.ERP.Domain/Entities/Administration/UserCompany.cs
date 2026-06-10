using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class UserCompany
    {
        public int UserCompanyId { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int DesignationId { get; set; }
        public int? EmployeeId { get; set; }
        public string ComapnyName { get; set; }
        public string DesignationName { get; set; }
        public bool? IsDefault { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

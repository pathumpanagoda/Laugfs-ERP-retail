using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class UserDepartment
    {
        public int UserDepartmentId { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }
        public string CompanyName { get; set; }
        public string DepartmentName { get; set; }
        public bool? IsDefault { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

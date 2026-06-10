using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class UserDivision
    {
        public int UserDivisionId { get; set; }
        public int UserId { get; set; }
        public int DivisionId { get; set; }
        public int DepartmentId { get; set; }
        public string CompanyName { get; set; }
        public string DepartmentName { get; set; }
        public string DivisionName { get; set; }
        public bool? IsDefault { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}

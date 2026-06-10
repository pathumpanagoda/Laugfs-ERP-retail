using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class UserDepartmentFilter
    {
        public int UserId { get; set; }
        public bool IsFilteredByDepartment { get; set; }
        public int? DefaultDepartmentId { get; set; }
    }
}

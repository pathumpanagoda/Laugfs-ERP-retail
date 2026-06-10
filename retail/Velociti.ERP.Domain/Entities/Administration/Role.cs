using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Role
    {
        public int RoleId { get; set; }
        public int? CompanyId { get; set; }
        public string RoleName { get; set; }
    }
}

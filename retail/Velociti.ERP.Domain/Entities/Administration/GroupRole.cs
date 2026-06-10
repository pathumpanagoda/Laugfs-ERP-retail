using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class GroupRole
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }

    }
}

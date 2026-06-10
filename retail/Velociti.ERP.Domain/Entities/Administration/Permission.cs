using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Permission
    {
        public enum PermissionEnum
        {
            Create = 1,
            Update = 2,
            Delete = 4,
            Retrieve = 8,
            Approve = 16
        }

        public int PermissionId { get; set; }
        public int? CompanyId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public int? GroupId { get; set; }
        public int? RoleId { get; set; }
        public string RoleName { get; set; }
        public int CrudPermission { get; set; }
        public string PermissionName { get; set; }
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
        public bool Retrieve { get; set; }
        public bool Approve { get; set; }
    }
}

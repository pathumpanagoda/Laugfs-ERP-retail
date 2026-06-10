using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Models
{
    public class AuthResponse
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public long ExpiresIn { get; set; }
        public string Error { get; set; }
        public User User { get; set; }
        public IEnumerable<Permission> Permissions { get; set; }
    }

    public class User
    {
        public int UserId { get; set; }
        public int EmployeeId { get; set; }
        public string Fullname { get; set; }
        public string DisplayName { get; set; }
        public int DefaultCompanyId { get; set; }
        public int? DefaultDepartmentId { get; set; }
        public byte? DesignationTypeEnum { get; set; }
        public string DesignationName { get; set; }
        public string NotificationMessage { get; set; }
    }

    public class Permission
    {
        public enum PermissionEnum
        {
            Create = 1,
            Update = 2,
            Delete = 4,
            Retrieve = 8,
            Approve = 16,
            Download = 32
        }

        public int PermissionId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public int? GroupId { get; set; }
        public int? RoleId { get; set; }
        public string RoleName { get; set; }
        public int CrudPermission { get; set; }
        public string PermissionName { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Auth;
using Web.Models;

namespace Web.Controllers.Foundation
{
    public abstract class BaseController : Controller
    {
        private readonly IUserSession _userSession;

        public int DesignationEnum { get; set; }
        public static List<Permission> UserPermissions { get; set; }

        public BaseController()
        {
            try
            {
                _userSession = new UserSession();

                ViewBag.UserId = _userSession.UserId;
                ViewBag.EmployeeId = _userSession.EmployeeId;
                ViewBag.UserFullName = _userSession.UserFullName;
                ViewBag.UserName = _userSession.Username;
                ViewBag.AccessToken = _userSession.BearerToken;
                ViewBag.DefaultCompanyId = _userSession.DefaultCompanyId;
                ViewBag.DefaultDepartmentId = _userSession.DefaultDepartmentId;
                ViewBag.DesignationTypeEnum = _userSession.DesignationTypeEnum;
                ViewBag.DesignationName = _userSession.DesignationName;
                ViewBag.Notification = _userSession.Notification;

                var userPermissionClaims = _userSession.FindAllClaims(UserSession.UserPermission);
                var userPermissions = new List<Permission>();
                foreach (var claim in userPermissionClaims)
                {
                    var claimValues = claim.Value.Split('|');

                    var permission = new Permission
                    {
                        ModuleName = claimValues[0],
                        ResourceName = claimValues[1],
                        CrudPermission = Convert.ToInt32(claimValues[2])
                    };

                    userPermissions.Add(permission);
                }

                UserPermissions = userPermissions;

                DesignationEnum = String.IsNullOrEmpty(_userSession.DesignationTypeEnum) ? 0 : Convert.ToInt32(_userSession.DesignationTypeEnum);
            }
            catch
            {
                using (var accountController = new AccountController())
                {
                    accountController.Login(string.Empty);
                }
            }
        }

        public static bool IsModuleAssigned(string moduleName, string designationEnum)
        {
            if (designationEnum != null && (designationEnum.Equals("254") || designationEnum.Equals("255"))) //System Administrator
                return true;

            var modulePermission = UserPermissions.FirstOrDefault(p => p.ModuleName == moduleName);
            if (modulePermission != null)
                return true;

            return false;
        }

        public static bool IsResourceAssigned(string resourceName, string designationEnum)
        {
            if (designationEnum != null && (designationEnum.Equals("254") || designationEnum.Equals("255"))) //System Administrator
                return true;

            var resourcePermission = UserPermissions.FirstOrDefault(p => p.ResourceName == resourceName);
            if (resourcePermission != null)
                return true;

            return false;
        }

        public static bool IsPermissionAssigned(string resourceName, Permission.PermissionEnum permissionEnum, string designationEnum)
        {
            if (designationEnum != null && (designationEnum.Equals("254") || designationEnum.Equals("255"))) //System Administrator
                return true;

            var resourcePermissions = UserPermissions.Where(p => p.ResourceName == resourceName);
            int crudPermission = 0;
            foreach (var permission in resourcePermissions)
            {
                crudPermission = crudPermission | permission.CrudPermission;
            }

            return (crudPermission & (int)permissionEnum) > 0;
        }
    }
}
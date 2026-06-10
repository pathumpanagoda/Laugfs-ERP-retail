using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class AuthorizationController : BaseController
    {
        // GET: Authorization
        public ActionResult Roles()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Roles", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Roles", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Roles", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Authorization/Roles.cshtml");
        }

        public ActionResult Groups()
        {
            return View("~/Views/Administration/Authorization/Groups.cshtml");
        }

        public ActionResult GroupRoleMapping()
        {
            return View("~/Views/Administration/Authorization/GroupRoleMapping.cshtml");
        }

        public ActionResult UserGroupMapping()
        {
            return View("~/Views/Administration/Authorization/UserGroupMapping.cshtml");
        }

        public ActionResult UserRoleMapping()
        {

            ViewBag.CanCreate = IsPermissionAssigned("User - Role Mapping", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("User - Role Mapping", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Authorization/UserRoleMapping.cshtml");
        }

        public ActionResult Permissions()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Permissions", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Permissions", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Permissions", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Authorization/Permissions.cshtml");
        }
    }
}
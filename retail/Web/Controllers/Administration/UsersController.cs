using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class UsersController : BaseController
    {
        // GET: Users
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Users", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Users", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Users", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Users/Index.cshtml");
        }

        public ActionResult All()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Users", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Users", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Users", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Users/All.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New User";
            ViewBag.SelectedUserId = 0;

            return View("~/Views/Administration/Users/UserForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit User";
            ViewBag.SelectedUserId = id;

            return View("~/Views/Administration/Users/UserForm.cshtml");
        }

        public ActionResult OperationalUnitMapping(int id)
        {
            ViewBag.SelectedUserId = id;

            return View("~/Views/Administration/Users/OperationalUnitMapping.cshtml");
        }
    }
}
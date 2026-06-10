using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class TyreSpecificationsController : BaseController
    {
        // GET: TyreSpecifications
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Tyre Specifications", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Tyre Specifications", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Tyre Specifications", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/TyreSpecifications/Index.cshtml");
        }
    }
}
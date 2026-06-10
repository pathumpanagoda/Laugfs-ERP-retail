using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class UnitOfMeasuresController : BaseController
    {
        // GET: UnitOfMeasures
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Unit Of Measures", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Unit Of Measures", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Unit Of Measures", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/UnitOfMeasure/Index.cshtml");
        }
    }
}
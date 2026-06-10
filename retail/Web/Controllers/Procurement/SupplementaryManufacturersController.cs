using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class SupplementaryManufacturersController : BaseController
    {
        // GET: SupplementaryManufacturers
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Supplementary Manufacturers", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Supplementary Manufacturers", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Supplementary Manufacturers", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/SupplementaryManufacturers/Index.cshtml");
        }
    }
}
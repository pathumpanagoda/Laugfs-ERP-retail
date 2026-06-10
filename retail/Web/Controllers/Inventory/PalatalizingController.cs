using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class PalatalizingController : BaseController  
    {
        // GET: Palatalizing
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Palatalizing", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Palatalizing", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Palatalizing", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/Palatalizing/Index.cshtml");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class QCParametersController : BaseController  
    {
        // GET: QCParameters
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("QC Parameters", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("QC Parameters", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("QC Parameters", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/QCParameters/Index.cshtml");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class QCParameterMappingsController : BaseController    
    {
        // GET: QCParameters
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("QC Parameter Mappings", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("QC Parameter Mappings", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("QC Parameter Mappings", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/QCParameterMappings/Index.cshtml");
        }
    }
}
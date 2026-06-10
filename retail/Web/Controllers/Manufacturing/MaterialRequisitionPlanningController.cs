using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class MaterialRequisitionPlanningController : BaseController   
    {
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Material Requisition Planning", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Material Requisition Planning", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Material Requisition Planning", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/MaterialRequisitionPlanning/Index.cshtml");
        }
    }
}
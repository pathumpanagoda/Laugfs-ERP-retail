using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class MachineVisualPlansController : BaseController  
    {
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Machines Visual Plans", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Machines Visual Plans", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Machines Visual Plans", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/MachineVisualPlans/Index.cshtml");
        }

        // GET: MachineVisualPlan
        public ActionResult MachineVisualPlan()
        {
            return View("~/Views/Manufacturing/MachineVisualPlans/MachineVisualPlan.cshtml");
        }        
    }
}
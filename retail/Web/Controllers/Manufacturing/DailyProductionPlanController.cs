using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class DailyProductionPlanController : BaseController  
    {
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Material Requisition Planning", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/DailyProductionPlan/Index.cshtml");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class ServiceOrderDeskController : BaseController
    {
        // GET: ServiceOrderDesk
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Order Desk", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Order Desk", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Order Desk", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/ServiceOrderDesk/Index.cshtml");
        }
    }
}

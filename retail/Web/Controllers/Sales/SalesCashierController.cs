using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class SalesCashierController : BaseController
    {
        // GET: SalesCashier
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Sales Cashier", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Cashier", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Cashier", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesCashier/Index.cshtml");
        }
    }
}
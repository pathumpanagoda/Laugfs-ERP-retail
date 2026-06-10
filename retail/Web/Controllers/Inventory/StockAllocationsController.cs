using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class StockAllocationsController : BaseController
    {
        // GET: StockAllocations
        public ActionResult Index()
        {
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Allocation Manager", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockAllocations/Index.cshtml");
        }
    }
}
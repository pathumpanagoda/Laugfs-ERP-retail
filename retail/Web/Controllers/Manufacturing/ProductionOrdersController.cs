using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class ProductionOrdersController : BaseController
    {
        // GET: ProductionOrders
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Production Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Production Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Production Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/ProductionOrders/Index.cshtml");
        }

        public ActionResult SemiFinishedGoods()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Compound Production Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Compound Production Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Compound Production Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/ProductionOrders/SemiFinishedGoods.cshtml");
        }

        public ActionResult BarcodePrintPreview(string barcode, string productName)
        {
            ViewBag.Barcode = barcode;
            ViewBag.ProductName = productName;

            return View("~/Views/Manufacturing/ProductionOrders/BarcodePrintPreview.cshtml");
        }
    }
}
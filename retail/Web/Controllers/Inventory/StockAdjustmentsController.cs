using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class StockAdjustmentsController : BaseController
    {
        // GET: InternalOrders
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockAdjustments/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockAdjustments/Approval.cshtml");
        }

        public ActionResult New()  
        {
            ViewBag.Title = "Stock Adjustment Note";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/StockAdjustments/StockAdjustmentForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Stock Adjustment";
            ViewBag.Id = id;

            return View("~/Views/Inventory/StockAdjustments/StockAdjustmentForm.cshtml");
        }

        public ActionResult NewStockAdjusmentNote()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Adjustments", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockAdjustments/StockAdjustmentNote.cshtml");
        }
    }
}
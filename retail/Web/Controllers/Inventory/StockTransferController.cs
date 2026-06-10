using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class StockTransferController : BaseController
    {
        // GET: StockTransfer
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Transfers", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Transfers", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Transfers", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockTransfer/Index.cshtml");
        }
        public ActionResult Edit(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Edit Stock Transfer";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/StockTransfer/StockTransferForm.cshtml");
        }

        public ActionResult New()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Add Stock Transfer";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/StockTransfer/StockTransferForm.cshtml");
        }

        public ActionResult GatePassReceiptTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Inventory/StockTransfer/GatePassReceiptTemplate.cshtml");
        }

        public ActionResult AODReceiptTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Inventory/StockTransfer/AODReceiptTemplate.cshtml");
        }
    }
}
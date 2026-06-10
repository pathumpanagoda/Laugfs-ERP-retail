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
    public class ConsignmentStockTransferController : BaseController
    {
        // GET: ConsignmentStockTransfer
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Consignmet Stock Transfers", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Consignmet Stock Transfers", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Consignmet Stock Transfers", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ConsignmentStockTransfer/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Edit Consignment Stock Transfer";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/ConsignmentStockTransfer/ConsignmentStockTransferForm.cshtml");
        }

        public ActionResult New()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Add Consignment Stock Transfer";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/ConsignmentStockTransfer/ConsignmentStockTransferForm.cshtml");
        }
    }
}
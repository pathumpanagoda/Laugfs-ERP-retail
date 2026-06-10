using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class StockTransferReceiptsController : BaseController  
    {
        // GET: InternalReturns
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Transfer Receipts", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Transfer Receipts", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Transfer Receipts", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockTransferReceipts/Index.cshtml");
        }

        //public ActionResult New()  
        //{
        //    ViewBag.Title = "New Stock Transfer Receipt";
        //    ViewBag.Id = 0;

        //    return View("~/Views/Inventory/StockTransferReceipts/StockTransferReceiptForm.cshtml");
        //}

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Stock Transfer Receipt";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/StockTransferReceipts/StockTransferReceiptForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Inventory/StockTransferReceipts/ReceiptTemplate.cshtml");
        }
    }
}
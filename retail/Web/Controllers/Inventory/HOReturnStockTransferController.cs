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
    public class HOReturnStockTransferController : BaseController
    {
        // GET: HOReturnStockTransfer
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("HO Return Stock Transfers", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("HO Return Stock Transfers", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("HO Return Stock Transfers", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/HOReturnStockTransfer/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Edit HO Return Stock Transfer";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/HOReturnStockTransfer/HOReturnStockTransferForm.cshtml");
        }

        public ActionResult New()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Add HOReturn Stock Transfer";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/HOReturnStockTransfer/HOReturnStockTransferForm.cshtml");
        }
    }
}
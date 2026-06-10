using ExcelDataReader;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Inventory
{
    public class StockCountSheetsController : BaseController  
    {
        public object JSONConvert { get; private set; }

        // GET: StockTake
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Count Sheets", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Count Sheets", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Count Sheets", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockCountSheets/Index.cshtml");
        }
        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Stock Count Sheets";
            ViewBag.Id = id;

            return View("~/Views/Inventory/StockCountSheets/StockCountSheetsForm.cshtml");
        }

        public ActionResult New()
        {

            //ViewBag.PageHeading = "Add Stock Count Sheets";
            ViewBag.PageHeading = "Stock Counting Sheets";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/StockCountSheets/StockCountSheetsForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Id = id;
            ViewBag.Client = clientName;
            return View("~/Views/Inventory/StockCountSheets/ReceiptTemplate.cshtml");
        }
    }
}
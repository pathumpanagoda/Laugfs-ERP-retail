using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Inventory
{
    public class InventoryReportsController : BaseController  
    {
        public ActionResult StockDetailReport()      
        {
            return View("~/Views/Inventory/InventoryReports/StockDetailReport.cshtml");
        }
    }
}
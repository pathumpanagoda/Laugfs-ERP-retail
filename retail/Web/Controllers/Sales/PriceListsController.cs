using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class PriceListsController : BaseController
    {
        // GET: PriceLists
        public ActionResult Index()
        {
            return View("~/Views/Sales/PriceLists/Index.cshtml");
        }

        public ActionResult DownloadPriceListXlsx()
        {
            byte[] fileContents;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("PriceList");

                #region Header row
                worksheet.Cells[1, 1].Value = "ProductCode";
                worksheet.Cells[1, 2].Value = "MRP";
                worksheet.Cells[1, 3].Value = "Provision";
                worksheet.Cells[1, 1, 1, 3].Style.Font.Bold = true;
                #endregion

                fileContents = package.GetAsByteArray();
            }

            return File(fileContents: fileContents
                        , contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        , fileDownloadName: $"PriceList_{DateTime.Now.Ticks}.xlsx");
        }
    }
}
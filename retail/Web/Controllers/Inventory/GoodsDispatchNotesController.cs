//using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Inventory
{
    public class GoodsDispatchNotesController : BaseController
    {
        // GET: GoodsDispatchNotes
        public ActionResult Index()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Client = clientName;
            ViewBag.CanCreate = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/GoodsDispatchNotes/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Goods Dispatch Notes", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Inventory/GoodsDispatchNotes/Approval.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            ViewBag.GoodsDispatchNoteId = 0;
            return View("~/Views/Inventory/GoodsDispatchNotes/GoodsDispatchNoteForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.GoodsDispatchNoteId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Inventory/GoodsDispatchNotes/GoodsDispatchNoteForm.cshtml");
        }

        public ActionResult View(int id)
        {
            ViewBag.GoodsDispatchNoteId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Inventory/GoodsDispatchNotes/GoodsDispatchNoteForm.cshtml");
        }

        //public ActionResult ReceiptTemplate(string title, string ReportName, int id, string MarginTop, string MarginBottom, string ReportHeight, string ReportWidth)
        //{
        //    string templateURL = ConfigurationManager.AppSettings["ReceiptIFrameURL"];

        //    var rptInfo = new ReportInfoModel
        //    {
        //        PageTitle = title,
        //        ReportName = ReportName,
        //        ReportURL = String.Format("{3}?ReportName={0}&TxnId={1}&Height={2}&MarginTop={4}&MarginBottom={5}&ReportHeight={6}&ReportWidth={7}"
        //                    , ReportName, id, 950, templateURL, MarginTop, MarginBottom, ReportHeight, ReportWidth),
        //        Width = 100,
        //        Height = 950
        //    };

        //    return View("~/Views/Inventory/GoodsDispatchNotes/ReceiptTemplate.cshtml", rptInfo);
        //}

        public ActionResult GatePassReceiptTemplate(int id)  
        {
            ViewBag.Id = id;

            return View("~/Views/Inventory/GoodsDispatchNotes/GatePassReceiptTemplate.cshtml");
        }

        public ActionResult GatePassAODReceiptTemplate(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Inventory/GoodsDispatchNotes/GatePassAODReceiptTemplate.cshtml");
        }

        public ActionResult AODReceiptTemplate(int id)  
        {
            ViewBag.Id = id;

            return View("~/Views/Inventory/GoodsDispatchNotes/AODReceiptTemplate.cshtml");
        }

        public ActionResult AODReceiptNewTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Inventory/GoodsDispatchNotes/AODReceiptNewTemplate.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;
            return View("~/Views/Inventory/GoodsDispatchNotes/ReceiptTemplate.cshtml");
        }

        public ActionResult DownloadXlsx(int companyId, DateTime startDate, DateTime endDate)
        {
            byte[] fileContents;

            string stStartDate = startDate.Date.ToString("yyyy-MM-dd");
            string stEndDate = endDate.Date.AddDays(1).ToString("yyyy-MM-dd");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("GDNs");

                #region Header row
                worksheet.Cells[1, 1].Value = "CV_CODE";
                worksheet.Cells[1, 2].Value = "aod_date";
                worksheet.Cells[1, 3].Value = "doc_number";
                worksheet.Cells[1, 4].Value = "product_code";
                worksheet.Cells[1, 5].Value = "product_name";
                worksheet.Cells[1, 6].Value = "delivery_qty";
                worksheet.Cells[1, 7].Value = "um_qty";
                worksheet.Cells[1, 8].Value = "list_price";
                worksheet.Cells[1, 9].Value = "SFA_PO_Ref";
                worksheet.Cells[1, 1, 1, 9].Style.Font.Bold = true;
                #endregion                

                IEnumerable<GDNsViewModel> gdns = null; 

                using (var client = new HttpClient())
                {
                    string serviceURL = ConfigurationManager.AppSettings["ServiceUrl"];
                    client.BaseAddress = new Uri(serviceURL);
                    //HTTP GET
                    var responseTask = client.GetAsync("Inventory/GoodsDispatchNotes/ForDownload/" + companyId + "/startDate/" + stStartDate + "/endDate/" + stEndDate);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<IList<GDNsViewModel>>();
                        readTask.Wait();

                        gdns = readTask.Result;
                    }
                    else //web api sent error response 
                    {
                        //log response status here..

                        gdns = Enumerable.Empty<GDNsViewModel>();

                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }

                    var i = 2;
                    foreach (var gdn in gdns)
                    {
                        #region other rows
                        worksheet.Cells[i, 1].Value = gdn.CustomerCode;// "CV_CODE";
                        worksheet.Cells[i, 2].Value = gdn.DocDate.ToString("yyyy-MM-dd");// "aod_date";
                        worksheet.Cells[i, 3].Value = gdn.DocNumber;// "doc_number";
                        worksheet.Cells[i, 4].Value = gdn.ProductCode;// "product_code";
                        worksheet.Cells[i, 5].Value = gdn.ProductName;// "product_name";
                        worksheet.Cells[i, 6].Value = gdn.Quantity;//  "delivery_qty";
                        worksheet.Cells[i, 7].Value = gdn.DocUnitOfMeasureName; // "um_qty";
                        worksheet.Cells[i, 8].Value = gdn.Price; // "list_price";
                        worksheet.Cells[i, 9].Value = gdn.CustomerReference;// "SFA_PO_Ref";
                        i++;
                        #endregion

                    }
                }

                fileContents = package.GetAsByteArray();
            }

            if (fileContents == null || fileContents.Length == 0)
            {
                return HttpNotFound();
            }

            return File(
                fileContents: fileContents,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: "GDN" + DateTime.Now.Ticks + ".xlsx"
                );
        }

    }
}
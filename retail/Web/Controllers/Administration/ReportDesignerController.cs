using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.ReportStorage;

namespace Web.Controllers.Administration
{
    public class ReportDesignerController : BaseController
    {
        // GET: ReportDesigner
        public ActionResult Index()
        {
            return View("~/Views/Administration/ReportDesigner/Index.cshtml");
        }

        public ActionResult Viewer(int id)
        {
            ViewBag.ReportUrl = id.ToString();

            return View("~/Views/Administration/ReportDesigner/Viewer.cshtml");
        }

        public ActionResult ViewerWithModel(int userId, int companyId, string reportName)
        {
            ERPReportStorageWebExtension ReportStorageWebExtension = new ERPReportStorageWebExtension();

            //using (MemoryStream ms = new MemoryStream(ReportStorageWebExtension.GetData(id.ToString())))
            //{
            //    var report = XtraReport.FromStream(ms);
            //    report.Parameters["CompanyId"].Value = companyId;

            //    return View("~/Views/Administration/ReportDesigner/ViewerWithModel.cshtml", report);
            //}

            using (MemoryStream ms = new MemoryStream(ReportStorageWebExtension.GetDataByName(reportName)))
            {
                var report = XtraReport.FromStream(ms);
                report.Parameters["UserId"].Value = userId;
                report.Parameters["CompanyId"].Value = companyId;

                return View("~/Views/Administration/ReportDesigner/ViewerWithModel.cshtml", report);
            }
        }

        public ActionResult ReceiptViewerWithModel(int txnId, int companyId, string reportName)
        {
            ERPReportStorageWebExtension ReportStorageWebExtension = new ERPReportStorageWebExtension();

            using (MemoryStream ms = new MemoryStream(ReportStorageWebExtension.GetDataByName(reportName)))
            {
                var report = XtraReport.FromStream(ms);
                report.Parameters["TxnId"].Value = txnId;

                return View("~/Views/Administration/ReportDesigner/ReceiptViewerWithModel.cshtml", report);
            }
        }
    }
}
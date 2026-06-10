using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Web.ReportStorage
{
    public class CustomWebDocumentViewerReportResolver : IWebDocumentViewerReportResolver
    {
        ERPReportStorageWebExtension ReportStorageWebExtension { get; }
        public CustomWebDocumentViewerReportResolver(ERPReportStorageWebExtension reportStorageWebExtension)
        {
            ReportStorageWebExtension = reportStorageWebExtension ?? throw new ArgumentNullException(nameof(reportStorageWebExtension));
        }

        public XtraReport Resolve(string reportEntry)
        {
            using (MemoryStream ms = new MemoryStream(ReportStorageWebExtension.GetData(reportEntry)))
            {
                var report = XtraReport.FromStream(ms);

                //initialize parameters based on the current UserId  
                return report;
            }
        }
    }
}
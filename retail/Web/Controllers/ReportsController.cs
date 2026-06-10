using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Reporting.WebForms;
using Web.Controllers.Foundation;

namespace Web.Controllers
{
    public class ReportsController : BaseController
    {
        //From Web.config - <add name="reERPConnectionString" connectionString="Data Source=SHEHAN-HP15S\SQLEXPRESS;Initial Catalog=reERP;User ID=erp;Password=erp;TrustServerCertificate=True" providerName="System.Data.SqlClient" />
        private readonly string _reportDbConnection = ConfigurationManager.ConnectionStrings["reERPConnectionString"].ConnectionString;
        private readonly string _appDbConnection = ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString;
        #region Inventory Module
        public ActionResult StockMovement()
        {
            return View("~/Views/Inventory/Reports/StockMovement.cshtml");
        }

        public ActionResult StockSummary()
        {
            return View("~/Views/Inventory/Reports/StockSummary.cshtml");
        }

        public ActionResult StockReconciliationDetail()
        {
            return View("~/Views/Inventory/Reports/StockReconciliationDetail.cshtml");
        }

        public ActionResult RawMaterialPlanning()
        {
            return View("~/Views/Inventory/Reports/RawMaterialPlanning.cshtml");
        }
        public ActionResult StockMovementSummary()
        {
            return View("~/Views/Inventory/Reports/StockMovementSummary.cshtml");
        }

        public ActionResult StockValuation()
        {
            return View("~/Views/Inventory/Reports/StockValuation.cshtml");
        }

        public ActionResult GoodsReceiveNoteDetail_Sothys()
        {
            return View("~/Views/Inventory/Reports/GRNDetailReport_Sothys.cshtml");
        }

        public ActionResult StockTransfer()
        {
            return View("~/Views/Inventory/Reports/StockTransfer.cshtml");
        }
        public ActionResult GRNSummaryDetailReport()
        {
            return View("~/Views/Inventory/Reports/GRNSummaryReport_Sothys.cshtml");
        }

        public ActionResult GRNSummaryReport()
        {
            return View("~/Views/Inventory/Reports/GRNSummaryReport.cshtml");
        }

        public ActionResult GRNDetailReport()
        {
            return View("~/Views/Inventory/Reports/GRNDetailReport.cshtml");
        }
        #endregion

        #region Procurment Module
        public ActionResult Quotations()
        {
            return View("~/Views/Procurement/Reports/Quotations.cshtml");
        }

        public ActionResult PendingPOStatus()
        {
            return View("~/Views/Procurement/Reports/PendingPOStatus.cshtml");
        }
        public ActionResult PurchaseOrder_Sothys()
        {
            return View("~/Views/Procurement/Reports/PurchaseOrder_Sothys.cshtml");
        }

        public ActionResult PurchaseOrderSummary_Sothys()
        {
            return View("~/Views/Procurement/Reports/PurchaseOrderSummary_Sothys.cshtml");
        }
        public ActionResult PRListing()
        {
            return View("~/Views/Procurement/Reports/PRListing.cshtml");
        }
        public ActionResult POListing()
        {
            return View("~/Views/Procurement/Reports/POListing.cshtml");
        }


        

        [HttpGet]
        public JsonResult GetSupplierFilters()
        {
            try
            {
                List<string> suppliers = new List<string>();

                using (SqlConnection conn = new SqlConnection(_appDbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("prc.GetSuppliersForPOReport", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            suppliers.Add(reader["SupplierName"].ToString());
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        Suppliers = suppliers
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult POListingReport(string startDate, string endDate, string supplierName = null)
        {
            try
            {
                // Validate and parse dates
                var dateRange = ParsePOListingDateRange(startDate, endDate);
                if (!dateRange.IsValid)
                {
                    return Json(new { success = false, message = dateRange.ErrorMessage });
                }

                // Don't convert "ALL" to null - pass it directly to the stored procedure
                supplierName = string.IsNullOrWhiteSpace(supplierName) ? "ALL" : supplierName.Trim();

                // Log the parameters for debugging
                System.Diagnostics.Debug.WriteLine($"Generating report with params: StartDate={dateRange.StartDate}, EndDate={dateRange.EndDate}, SupplierName={supplierName}");

                // Fetch data
                DataTable reportData = GetPOListingData(dateRange.StartDate, dateRange.EndDate, supplierName);
                if (reportData == null)
                {
                    return Json(new { success = false, message = "Failed to retrieve data from database." });
                }

                if (reportData.Rows.Count == 0)
                {
                    return Json(new { success = false, message = "No data found for the selected filters." });
                }

                // Log the row count for debugging
                System.Diagnostics.Debug.WriteLine($"Retrieved {reportData.Rows.Count} rows from database");

                // Generate and return PDF
                string displaySupplier = supplierName == "ALL" ? "All Suppliers" : supplierName;
                byte[] pdfBytes = GeneratePOLisitingPdfReport(reportData, dateRange.StartDate, dateRange.EndDate, displaySupplier);
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return Json(new { success = false, message = "Report generation failed. Check server logs for details." });
                }

                // Log successful PDF generation
                System.Diagnostics.Debug.WriteLine($"PDF generated successfully with size: {pdfBytes.Length} bytes");

                return File(pdfBytes, "application/pdf", "POListingReport.pdf");
            }
            catch (Exception ex)
            {
                // Log the full exception
                System.Diagnostics.Debug.WriteLine($"Exception in POListingReport: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"Inner stack trace: {ex.InnerException.StackTrace}");
                }

                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        private class DateRangeResult
        {
            public DateTime StartDate;
            public DateTime EndDate;
            public bool IsValid = true;
            public string ErrorMessage;
        }

        private DateRangeResult ParsePOListingDateRange(string startDateStr, string endDateStr)
        {
            var result = new DateRangeResult();
            const string format = "yyyy-MM-dd";

            if (string.IsNullOrWhiteSpace(startDateStr) || string.IsNullOrWhiteSpace(endDateStr))
            {
                result.IsValid = false;
                result.ErrorMessage = "Start Date and End Date are required.";
                return result;
            }

            if (!DateTime.TryParseExact(startDateStr, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate))
            {
                result.IsValid = false;
                result.ErrorMessage = "Invalid Start Date format.";
                return result;
            }

            if (!DateTime.TryParseExact(endDateStr, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
            {
                result.IsValid = false;
                result.ErrorMessage = "Invalid End Date format.";
                return result;
            }

            if (endDate < startDate)
                (startDate, endDate) = (endDate, startDate);

            result.StartDate = startDate;
            result.EndDate = endDate;

            return result;
        }

        private DataTable GetPOListingData(DateTime startDate, DateTime endDate, string supplierName)
        {
            DataTable dt = new DataTable("PurchaseOrders");

            using (var con = new SqlConnection(_reportDbConnection))
            using (var cmd = new SqlCommand("[prc].[GetPOListingReport]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@SupplierName", supplierName);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }

        private byte[] GeneratePOLisitingPdfReport(DataTable reportData, DateTime startDate, DateTime endDate, string supplierName)
        {
            try
            {
                var report = new LocalReport();
                string reportPath = Server.MapPath("~/Reports/Nemsui/POListingReport.rdlc");

                if (!System.IO.File.Exists(reportPath))
                {
                    System.Diagnostics.Debug.WriteLine($"Report file not found at path: {reportPath}");
                    return null;
                }

                report.ReportPath = reportPath;

                // Log parameter values for debugging
                System.Diagnostics.Debug.WriteLine($"Setting report parameters: StartDate={startDate:yyyy-MM-dd}, EndDate={endDate:yyyy-MM-dd}, SupplierName={supplierName}");

                // Add parameters
                report.SetParameters(new[]
                {
            new ReportParameter("StartDate", startDate.ToString("yyyy-MM-dd")),
            new ReportParameter("EndDate", endDate.ToString("yyyy-MM-dd")),
            new ReportParameter("SupplierName", supplierName ?? "All Suppliers")
        });

                // Log DataTable info
                System.Diagnostics.Debug.WriteLine($"DataTable column count: {reportData.Columns.Count}");
                foreach (DataColumn col in reportData.Columns)
                {
                    System.Diagnostics.Debug.WriteLine($"Column: {col.ColumnName}, Type: {col.DataType.Name}");
                }
                System.Diagnostics.Debug.WriteLine($"DataTable row count: {reportData.Rows.Count}");

                report.DataSources.Clear();
                report.DataSources.Add(new ReportDataSource("PoListingDataset", reportData));

                Warning[] warnings;
                string[] streamIds;
                string mimeType, encoding, fileExtension;

                try
                {
                    byte[] result = report.Render("PDF", null, out mimeType, out encoding, out fileExtension, out streamIds, out warnings);

                    // Log warnings
                    if (warnings != null && warnings.Length > 0)
                    {
                        System.Diagnostics.Debug.WriteLine($"Report rendering produced {warnings.Length} warnings:");
                        foreach (var warning in warnings)
                        {
                            System.Diagnostics.Debug.WriteLine($"- Warning: {warning.Message}");
                        }
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error rendering report: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                    if (ex.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                        System.Diagnostics.Debug.WriteLine($"Inner stack trace: {ex.InnerException.StackTrace}");
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating report: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"Inner stack trace: {ex.InnerException.StackTrace}");
                }

                return null;
            }
        }
        [HttpGet]
        public JsonResult DiagnosePOReport()
        {
            try
            {
                var diagnostics = new List<string>();

                // Check if report file exists
                string reportPath = Server.MapPath("~/Reports/Nemsui/POListingReport.rdlc");
                bool reportExists = System.IO.File.Exists(reportPath);
                diagnostics.Add($"Report file exists: {reportExists}");

                if (!reportExists)
                {
                    // Try to find where the report might be
                    string reportsFolder = Server.MapPath("~/Reports");
                    if (System.IO.Directory.Exists(reportsFolder))
                    {
                        var reportFiles = System.IO.Directory.GetFiles(reportsFolder, "*.rdlc", System.IO.SearchOption.AllDirectories);
                        diagnostics.Add($"Found {reportFiles.Length} RDLC files in Reports folder:");
                        foreach (var file in reportFiles)
                        {
                            diagnostics.Add($"- {file.Replace(Server.MapPath("~/"), "")}");
                        }
                    }
                    else
                    {
                        diagnostics.Add("Reports folder does not exist");
                    }
                }

                // Check if we can connect to the database
                try
                {
                    using (var con = new SqlConnection(_reportDbConnection))
                    {
                        con.Open();
                        diagnostics.Add("Successfully connected to report database");
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    diagnostics.Add($"Database connection error: {ex.Message}");
                }

                // Check if the stored procedure exists
                try
                {
                    using (var con = new SqlConnection(_reportDbConnection))
                    {
                        con.Open();
                        using (var cmd = new SqlCommand("SELECT OBJECT_ID('[prc].[GetPOListingReport]')", con))
                        {
                            var result = cmd.ExecuteScalar();
                            diagnostics.Add($"Stored procedure exists: {(result != DBNull.Value && result != null)}");
                        }
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    diagnostics.Add($"Error checking stored procedure: {ex.Message}");
                }

                return Json(new { success = true, diagnostics }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GRNList()
        {
            return View("~/Views/Procurement/Reports/GRNList.cshtml");
        }

        [HttpGet]
        public JsonResult GetGRNFilters()
        {
            try
            {
                List<string> suppliers = new List<string>();

                using (SqlConnection conn = new SqlConnection(_appDbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("prc.GetSuppliersForPOReport", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            suppliers.Add(reader["SupplierName"].ToString());
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        Suppliers = suppliers
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult GenerateGRNListReport(DateTime startDate, DateTime endDate, string supplierName)
        {
            var localReport = new LocalReport();
            string reportPath = Server.MapPath("~/Reports/Nemsui/GRNListReport.rdlc");
            localReport.ReportPath = reportPath;

            // Set report parameters
            ReportParameter[] reportParameters = new ReportParameter[]
            {
            new ReportParameter("StartDate", startDate.ToString("yyyy-MM-dd")),
            new ReportParameter("EndDate", endDate.ToString("yyyy-MM-dd")),
            new ReportParameter("SupplierName", supplierName)
            };
            localReport.SetParameters(reportParameters);

            // Load data from stored procedure
            DataTable reportData = new DataTable();
            using (SqlConnection conn = new SqlConnection(_reportDbConnection))
            using (SqlCommand cmd = new SqlCommand("[inv].[GetGRNListingReport]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@SupplierName", supplierName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(reportData);
            }

            ReportDataSource rds = new ReportDataSource("GRNListDataset", reportData);
            localReport.DataSources.Clear();
            localReport.DataSources.Add(rds);

            string mimeType, encoding, fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] renderedBytes = localReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings
            );

            if (renderedBytes == null || renderedBytes.Length == 0)
                return Json(new { success = false, message = "No data to display." });

            return File(renderedBytes, "application/pdf");
        }

        public ActionResult ReturnPOList()
        {
            return View("~/Views/Procurement/Reports/ReturnPOList.cshtml");
        }

        [HttpPost]
        public ActionResult GenerateReturnPOListReport(DateTime startDate, DateTime endDate, string supplierName)
        {
            var localReport = new LocalReport();
            string reportPath = Server.MapPath("~/Reports/Nemsui/ReturnPOListReport.rdlc");
            localReport.ReportPath = reportPath;

            // Set report parameters
            ReportParameter[] reportParameters = new ReportParameter[]
            {
        new ReportParameter("StartDate", startDate.ToString("yyyy-MM-dd")),
        new ReportParameter("EndDate", endDate.ToString("yyyy-MM-dd")),
        new ReportParameter("SupplierName", supplierName)
            };
            localReport.SetParameters(reportParameters);

            // Load data from stored procedure
            DataTable reportData = new DataTable();
            using (SqlConnection conn = new SqlConnection(_reportDbConnection))
            using (SqlCommand cmd = new SqlCommand("[prc].[GetPurchaseReturnReport]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@SupplierName", supplierName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(reportData);
            }

            ReportDataSource rds = new ReportDataSource("ReturnPOListDataset", reportData);
            localReport.DataSources.Clear();
            localReport.DataSources.Add(rds);

            string mimeType, encoding, fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] renderedBytes = localReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings
            );

            if (renderedBytes == null || renderedBytes.Length == 0)
                return Json(new { success = false, message = "No data to display." });

            return File(renderedBytes, "application/pdf");
        }
        public ActionResult SRNList()
        {
            return View("~/Views/Procurement/Reports/SRNList.cshtml");
        }
        public ActionResult IssueList()
        {
            return View("~/Views/Procurement/Reports/IssueList.cshtml");
        }
        public ActionResult GoodTransfer()
        {
            return View("~/Views/Procurement/Reports/GoodTransfer.cshtml");
        }

        [HttpGet]
        public JsonResult GetWarehouseFilters()
        {
            try
            {
                List<string> warehouses = new List<string>();

                using (SqlConnection conn = new SqlConnection(_appDbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("prc.GetWarehousess", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            warehouses.Add(reader["WarehouseName"].ToString());
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        Warehouses = warehouses
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult GenerateGoodsTransferReport(DateTime startDate, DateTime endDate, string fromWarehouse, string toWarehouse)
        {
            var localReport = new LocalReport();
            string reportPath = Server.MapPath("~/Reports/Nemsui/GoodTransferListReport.rdlc");
            localReport.ReportPath = reportPath;

            // Set report parameters
            ReportParameter[] reportParameters = new ReportParameter[]
            {
        new ReportParameter("StartDate", startDate.ToString("yyyy-MM-dd")),
        new ReportParameter("EndDate", endDate.ToString("yyyy-MM-dd")),
        new ReportParameter("FromWarehouse", fromWarehouse),
        new ReportParameter("ToWarehouse", toWarehouse)
            };
            localReport.SetParameters(reportParameters);

            // Load data from stored procedure
            DataTable reportData = new DataTable();
            using (SqlConnection conn = new SqlConnection(_reportDbConnection))
            using (SqlCommand cmd = new SqlCommand("[inv].[GetStockTransferData]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@FromWarehouse", fromWarehouse);
                cmd.Parameters.AddWithValue("@ToWarehouse", toWarehouse);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(reportData);
            }

            ReportDataSource rds = new ReportDataSource("GoodTransferDataset", reportData);
            localReport.DataSources.Clear();
            localReport.DataSources.Add(rds);

            string mimeType, encoding, fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] renderedBytes = localReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings
            );

            if (renderedBytes == null || renderedBytes.Length == 0)
                return Json(new { success = false, message = "No data to display." });

            return File(renderedBytes, "application/pdf");
        }
        public ActionResult WastageList()
        {
            return View("~/Views/Procurement/Reports/WastageList.cshtml");
        }

        [HttpGet]
        public JsonResult GetDepartmentFilters()
        {
            try
            {
                List<string> departments = new List<string>();

                using (SqlConnection conn = new SqlConnection(_appDbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("prc.GetDepartments", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            departments.Add(reader["DepartmentName"].ToString());
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        Departments = departments
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult GenerateWastageReport(DateTime startDate, DateTime endDate, string departmentName)
        {
            var localReport = new LocalReport();
            string reportPath = Server.MapPath("~/Reports/Nemsui/WastageListReport.rdlc");
            localReport.ReportPath = reportPath;

            // Set report parameters
            ReportParameter[] reportParameters = new ReportParameter[]
            {
        new ReportParameter("StartDate", startDate.ToString("yyyy-MM-dd")),
        new ReportParameter("EndDate", endDate.ToString("yyyy-MM-dd")),
        new ReportParameter("DepartmentName", departmentName)
            };
            localReport.SetParameters(reportParameters);

            // Load data from stored procedure
            DataTable reportData = new DataTable();
            using (SqlConnection conn = new SqlConnection(_reportDbConnection))
            using (SqlCommand cmd = new SqlCommand("[inv].[GetWastageListReport]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@DepartmentName", departmentName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(reportData);
            }

            ReportDataSource rds = new ReportDataSource("WastageListDataset", reportData);
            localReport.DataSources.Clear();
            localReport.DataSources.Add(rds);

            string mimeType, encoding, fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] renderedBytes = localReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings
            );

            if (renderedBytes == null || renderedBytes.Length == 0)
                return Json(new { success = false, message = "No data to display." });

            return File(renderedBytes, "application/pdf");
        }

        #endregion

        #region Sales Module
        public ActionResult SalesOrderDetails()
        {
            return View("~/Views/Sales/Reports/SalesOrderDetails.cshtml");
        }

        public ActionResult SalesSummary()
        {
            return View("~/Views/Sales/Reports/SalesSummary.cshtml");
        }

        public ActionResult SalesServiceInvoice()
        {
            return View("~/Views/Sales/Reports/SalesServiceInvoice.cshtml");
        }
        public ActionResult TurnoverMargin()
        {
            return View("~/Views/Sales/Reports/TurnoverMargin.cshtml");
        }

        public ActionResult TurnoverMarginService()
        {
            return View("~/Views/Sales/Reports/TurnoverMarginService.cshtml");
        }

        public ActionResult CostofSales_Sothys()
        {
            return View("~/Views/Sales/Reports/CostofSales_Sothys.cshtml");
        }

        public ActionResult CostOfSalesServiceInvoice_Sothys()
        {
            return View("~/Views/Sales/Reports/CostOfSalesServiceInvoice_Sothys.cshtml");
        }

        public ActionResult SalesInvoiceWalkInSummary()
        {
            return View("~/Views/Sales/Reports/SalesInvoiceWalkInSummary.cshtml");
        }

        public ActionResult SalesInvoiceWalkInDetail()
        {
            return View("~/Views/Sales/Reports/SalesInvoiceWalkInDetail.cshtml");
        }

        public ActionResult TotalTurnover()
        {
            return View("~/Views/Sales/Reports/TotalTurnover.cshtml");
        }

        public ActionResult CreditSalesSummary()
        {
            return View("~/Views/Sales/Reports/CreditSalesSummary.cshtml");
        }

        public ActionResult CreditSalesDetail()
        {
            return View("~/Views/Sales/Reports/CreditSalesDetail.cshtml");
        }

        public ActionResult SalesInvoiceDetail()
        {
            return View("~/Views/Sales/Reports/SalesInvoiceDetail.cshtml");
        }

        public ActionResult SalesServiceInvoiceSummary()
        {
            return View("~/Views/Sales/Reports/SalesServiceInvoiceSummary.cshtml");
        }
        public ActionResult JobCommissionDetail()
        {
            return View("~/Views/Sales/Reports/JobCommissionDetail.cshtml");
        }

        public ActionResult CustomerLoyality_Sothys()
        {
            return View("~/Views/Sales/Reports/CustomerLoyality_Sothys.cshtml");
        }

        public ActionResult SalesCommissionDetail()
        {
            return View("~/Views/Sales/Reports/SalesCommissionDetail.cshtml");
        }
        public ActionResult JobCostBreakoutDetail()
        {
            return View("~/Views/Sales/Reports/JobCostBreakout_Sothys.cshtml");
        }
        public ActionResult ConsignmentSalesInvoiceDetail()
        {
            return View("~/Views/Sales/Reports/ConsignmentSalesInvoiceDetail.cshtml");
        }
        public ActionResult ConsignmentSalesInvoiceSummary()
        {
            return View("~/Views/Sales/Reports/ConsignmentSalesInvoiceSummary.cshtml");
        }
        public ActionResult CustomerPaymentDetail()
        {
            return View("~/Views/Sales/Reports/CustomerPaymentDetailReport_Sothys.cshtml");
        }
        public ActionResult StockMovementReport()
        {
            return View("~/Views/Sales/Reports/StockMovementReport.cshtml");
        }
        public ActionResult CustomerRetentionReport()
        {
            return View("~/Views/Sales/Reports/CustomerRetentionReport.cshtml");
        }
        public ActionResult CustomerBirthdayDetail_Sothys()
        {
            return View("~/Views/Sales/Reports/CustomerBirthdayDetailReport_Sothys.cshtml");
        }
        public ActionResult CustomerCertainAgeDetail_Sothys()
        {
            return View("~/Views/Sales/Reports/CustomerCertainAgeDetailReport_Sothys.cshtml");
        }
        public ActionResult CustomerServiceInfoDetail_Sothys()
        {
            return View("~/Views/Sales/Reports/CustomerServiceInfoDetail_Sothys.cshtml");
        }
        #endregion

        #region Finance Module
        public ActionResult SupplierAgingDetails()
        {
            return View("~/Views/Finance/Reports/SupplierAgingDetails.cshtml");
        }
        public ActionResult CustomerLedger()  
        {
            return View("~/Views/Finance/Reports/CustomerLedger.cshtml");
        }
        public ActionResult SupplierLedger()
        {
            return View("~/Views/Finance/Reports/SupplierLedger.cshtml");
        }
        public ActionResult CustomerAgingDetails()
        {
            return View("~/Views/Finance/Reports/CustomerAgingDetails.cshtml");
        }
        public ActionResult SupplierAgingSummary()
        {
            return View("~/Views/Finance/Reports/SupplierAgingSummary.cshtml");
        }
        public ActionResult CustomerAgingSummary()
        {
            return View("~/Views/Finance/Reports/CustomerAgingSummary.cshtml");
        }
        public ActionResult GLDetails()  
        {
            return View("~/Views/Finance/Reports/GLDetails.cshtml");
        }

        public ActionResult GLDetailReport_Sothys()
        {
            return View("~/Views/Finance/Reports/GLDetailReport_Sothys.cshtml");
        }

        public ActionResult TrialBalance()
        {
            return View("~/Views/Finance/Reports/TrialBalanceReport_Sothys.cshtml");
        }

        public ActionResult BankReconciliationSummary()
        {
            return View("~/Views/Finance/Reports/BankReconciliationSummary.cshtml");
        }

        public ActionResult BankReconciliationDetail()
        {
            return View("~/Views/Finance/Reports/BankReconciliationDetail.cshtml");
        }

        public ActionResult VatAndSVat()
        {
            return View("~/Views/Finance/Reports/VatAndSVat.cshtml");
        }

        public ActionResult OutboundPaymentDetailReport()
        {
            return View("~/Views/Finance/Reports/OutboundPaymentDetailReport.cshtml");
        }

        public ActionResult InboundReceiptDetailReport()
        {
            return View("~/Views/Finance/Reports/InboundReceiptDetailReport.cshtml");
        }

        public ActionResult PaymentAdviceDetailReport()
        {
            return View("~/Views/Finance/Reports/PaymentAdviceDetailReport.cshtml");
        }

        public ActionResult ReceiptAdviceDetailReport()
        {
            return View("~/Views/Finance/Reports/ReceiptAdviceDetailReport.cshtml");
        }
        #endregion

        #region Manufacturing Module
        public ActionResult CompoundStockReconciliationDetails()
        {
            return View("~/Views/Manufacturing/Reports/CompoundStockReconciliationDetails.cshtml");
        }
        public ActionResult DailyProductionPlanning()
        {
            return View("~/Views/Manufacturing/Reports/DailyProductionPlanning.cshtml");
        }
        public ActionResult DailyProduction()
        {
            return View("~/Views/Manufacturing/Reports/DailyProduction.cshtml");
        }
        public ActionResult MonthlyProduction()
        {
            return View("~/Views/Manufacturing/Reports/MonthlyProduction.cshtml");
        }
        public ActionResult ChemicalAndCompoundStockReconciliationSummary()
        {
            return View("~/Views/Manufacturing/Reports/ChemicalAndCompoundStockReconciliationSummary.cshtml");
        }
        public ActionResult WIPStock()
        {
            return View("~/Views/Manufacturing/Reports/WIPStock.cshtml");
        }
        public ActionResult StockReconciliationSummary()
        {
            return View("~/Views/Manufacturing/Reports/StockReconciliationSummary.cshtml");
        }
        public ActionResult MonthlyQualitySummary()
        {
            return View("~/Views/Manufacturing/Reports/MonthlyQualitySummary.cshtml");
        }
        public ActionResult MonthlyQualityDetail()
        {
            return View("~/Views/Manufacturing/Reports/MonthlyQualityDetail.cshtml");
        }
        
        #endregion
    }
}
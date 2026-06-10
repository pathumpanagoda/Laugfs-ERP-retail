using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.BLL;
using Web.Controllers.Foundation;
using Web.DTOs;

namespace Web.Controllers
{
    public class DataDumpsController : BaseController
    {
        #region GL Details
        public ActionResult GLDetails()
        {
            return View("~/Views/Finance/DataDumps/GLDetails.cshtml");
        }

        public FilePathResult DownloadGLDetails(ViewFormDTO viewFormDTO)
        {
            var chartOfAccountIdList = String.Join(",", viewFormDTO.ParameterFour);
            var supplierIdList = String.Join(",", viewFormDTO.ParameterFive);
            var customerIdList = String.Join(",", viewFormDTO.ParameterEight);
            var employeeIdList = String.Join(",", viewFormDTO.ParameterTwelve);
            var transactionTypeList = String.Join(",", viewFormDTO.ParameterThirteen);
            var transactionIDList = String.Join(",", viewFormDTO.ParameterFourteen);
            var currencyIdList = String.Join(",", viewFormDTO.ParameterFifteen);
            var asOfDate = viewFormDTO.ParameterOne;

            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "GLDetails_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GenerateGLDetailsFile(
                    chartOfAccountIdList
                , supplierIdList
                , customerIdList
                , employeeIdList
                , transactionTypeList
                , transactionIDList
                , currencyIdList
                , asOfDate == 1
                , viewFormDTO.StartDate.Value
                , viewFormDTO.EndDate.Value
                , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion


        #region Loading Plan Details
        public ActionResult LoadingPlanDetails()
        {
            return View("~/Views/Sales/DataDumps/LoadingPlanDetails.cshtml");
        }

        public FilePathResult DownloadLoadingPlanDetails(ViewFormDTO viewFormDTO)
        {
            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "LoadingPlanDetails_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GenerateLoadingPlanDetailsFile(
                  viewFormDTO.StartDate.Value
                , viewFormDTO.EndDate.Value
                , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        #region Sales Invoice Details
        public ActionResult SalesInvoiceDetails()
        {
            return View("~/Views/Sales/DataDumps/SalesInvoiceDetails.cshtml");
        }

        public FilePathResult DownloadSalesInvoiceDetails(ViewFormDTO viewFormDTO)
        {
            var customerIdList = String.Join(",", viewFormDTO.ParameterFour);
            var categoryEnumList = String.Join(",", viewFormDTO.ParameterFive);
            var brandIdList = String.Join(",", viewFormDTO.ParameterEight);
            var productIdList = String.Join(",", viewFormDTO.ParameterTwelve);
            var statusEnumList = String.Join(",", viewFormDTO.ParameterThirteen);

            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "SalesInvoiceDetails_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GenerateSalesInvoiceDetailsFile(
                   customerIdList
                 , categoryEnumList
                 , brandIdList
                 , productIdList
                 , statusEnumList
                 , viewFormDTO.StartDate.Value
                 , viewFormDTO.EndDate.Value
                 , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        #region Commercial Invoice Details
        public ActionResult CommercialInvoiceDetails()
        {
            return View("~/Views/Sales/DataDumps/CommercialInvoiceDetails.cshtml");
        }

        public FilePathResult DownloadCommercialInvoiceDetails(ViewFormDTO viewFormDTO)
        {
            var customerIdList = String.Join(",", viewFormDTO.ParameterFour);
            var brandIdList = String.Join(",", viewFormDTO.ParameterFive);
            var productIdList = String.Join(",", viewFormDTO.ParameterEight);

            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "CommercialInvoiceDetails_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GenerateCommercialInvoiceDetailsFile(
                   customerIdList
                 , brandIdList
                 , productIdList
                 , viewFormDTO.StartDate.Value
                 , viewFormDTO.EndDate.Value
                 , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        #region Commercial Invoice Summary
        public ActionResult CommercialInvoiceSummary()
        {
            return View("~/Views/Sales/DataDumps/CommercialInvoiceSummary.cshtml");
        }

        public FilePathResult DownloadCommercialInvoiceSummary(ViewFormDTO viewFormDTO)
        {
            var customerIdList = String.Join(",", viewFormDTO.ParameterFour);
            var categoryEnumList = String.Join(",", viewFormDTO.ParameterFive);
            var productIdList = String.Join(",", viewFormDTO.ParameterEight);

            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "CommercialInvoiceSummary_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GenerateCommercialInvoiceSummaryFile(
                   customerIdList
                 , categoryEnumList
                 , productIdList
                 , viewFormDTO.StartDate.Value
                 , viewFormDTO.EndDate.Value
                 , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        #region Performa Invoice Details
        public ActionResult PerformaInvoiceDetails()
        {
            return View("~/Views/Sales/DataDumps/PerformaInvoiceDetails.cshtml");
        }

        public FilePathResult DownloadPerformaInvoiceDetails(ViewFormDTO viewFormDTO)
        {
            var customerIdList = String.Join(",", viewFormDTO.ParameterFour);
            var categoryEnumList = String.Join(",", viewFormDTO.ParameterFive);
            var brandIdList = String.Join(",", viewFormDTO.ParameterEight);
            var productIdList = String.Join(",", viewFormDTO.ParameterTwelve);

            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "PerformaInvoiceDetails_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GeneratePerformaInvoiceDetailsFile(
                   customerIdList
                 , categoryEnumList
                 , brandIdList
                 , productIdList
                 , viewFormDTO.StartDate.Value
                 , viewFormDTO.EndDate.Value
                 , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        #region Performa Invoice Summary
        public ActionResult PerformaInvoiceSummary()
        {
            return View("~/Views/Sales/DataDumps/PerformaInvoiceSummary.cshtml");
        }

        public FilePathResult DownloadPerformaInvoiceSummary(ViewFormDTO viewFormDTO)
        {
            var customerIdList = String.Join(",", viewFormDTO.ParameterFour);
            var categoryEnumList = String.Join(",", viewFormDTO.ParameterFive);
            var productIdList = String.Join(",", viewFormDTO.ParameterEight);

            string filePath = Server.MapPath("~/uploadfiles");
            string fileName = "PerformaInvoiceSummary_" + DateTime.Now.Ticks + ".xlsx";

            filePath += ("\\" + fileName);

            ReportsBL.GenerateCommercialInvoiceSummaryFile(
                   customerIdList
                 , categoryEnumList
                 , productIdList
                 , viewFormDTO.StartDate.Value
                 , viewFormDTO.EndDate.Value
                 , filePath);

            return File(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion
    }
}
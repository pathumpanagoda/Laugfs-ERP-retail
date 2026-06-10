using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class SalesInvoicesController : BaseController
    {
        // GET: SalesInvoice
        public ActionResult Index()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            
            ViewBag.Client = clientName;
            ViewBag.CanCreate = IsPermissionAssigned("Sales Invoices", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Invoices", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Invoices", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesInvoice/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Sales Invoice";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/SalesInvoice/SalesInvoiceForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Sales/SalesInvoice/ReceiptTemplate.cshtml");
        }

        public ActionResult VATInvoicePrintPreview(int id)  
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Sales/SalesInvoice/VATReceiptTemplate.cshtml");
        }

        public ActionResult PrintBillingInstructionPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Sales/SalesInvoice/BillingInstructionPrint.cshtml");
        }

        public ActionResult VGMDocumentPrintPreview(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.Id = id;
            return View("~/Views/Sales/SalesInvoice/VGMDocumentPrint.cshtml");
        }
    }
}
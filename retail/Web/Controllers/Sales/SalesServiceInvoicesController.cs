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
   
    public class SalesServiceInvoicesController : BaseController
    {
        // GET: ServiceInvoices
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Invoices", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Invoices", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Invoices", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/ServiceInvoices/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Service Invoice";
            ViewBag.SalesInvoiceId = 0;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/ServiceInvoices/ServiceInvoiceForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Service Invoice";
            ViewBag.SalesInvoiceId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/ServiceInvoices/ServiceInvoiceForm.cshtml");
        }

        public ActionResult GatePassReceiptTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Sales/ServiceInvoices/GatePassReceiptTemplate.cshtml");
        }

        public ActionResult AODReceiptTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Sales/ServiceInvoices/AODReceiptTemplate.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Id = id;

            ViewBag.Client = clientName;
            return View("~/Views/Sales/ServiceInvoices/ReceiptTemplate.cshtml");
        }
    }
}
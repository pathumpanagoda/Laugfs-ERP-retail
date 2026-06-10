using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class ServiceInvoicesController : BaseController
    {
        // GET: ServiceInvoices
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Invoices", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Invoices", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Invoices", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/ServiceInvoices/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Service Invoice";
            ViewBag.ServiceInvoiceId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/ServiceInvoices/ServiceInvoiceForm.cshtml");
        }

        public ActionResult ReceiptTemplate(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Client = clientName;
            ViewBag.Id = id;

            return View("~/Views/Procurement/ServiceInvoices/ReceiptTemplate.cshtml");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class PerformaInvoiceController : BaseController
    {
        // GET: PerformaInvoice
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Performa Invoices", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Performa Invoices", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Performa Invoices", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/PerformaInvoice/Index.cshtml");
        }

        public ActionResult Desk()
        {
            return View("~/Views/Sales/PerformaInvoice/Desk.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Performa Invoice";
            ViewBag.Id = 0;

            return View("~/Views/Sales/PerformaInvoice/PerformaInvoiceForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Performa Invoice";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/PerformaInvoice/PerformaInvoiceForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Sales/PerformaInvoice/ReceiptTemplate.cshtml");
        }
    }
}
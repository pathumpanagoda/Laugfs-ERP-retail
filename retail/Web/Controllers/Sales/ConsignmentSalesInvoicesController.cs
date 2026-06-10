using System.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class ConsignmentSalesInvoicesController : BaseController
    {
        // GET: SalesInvoiceWalkIn
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Consignment Sales Invoices", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Consignment Sales Invoices", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Consignment Sales Invoices", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/ConsignmentSalesInvoice/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Consignment Sales Invoice";
            ViewBag.Id = id;
            ViewBag.CustomerId = 0;

            return View("~/Views/Sales/ConsignmentSalesInvoice/ConsignmentSalesInvoiceForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Sales/ConsignmentSalesInvoice/ReceiptTemplate.cshtml");
        }
    }
}
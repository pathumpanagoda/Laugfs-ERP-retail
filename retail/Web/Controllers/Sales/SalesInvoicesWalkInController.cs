using System.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class SalesInvoicesWalkInController : BaseController
    {
        // GET: SalesInvoiceWalkIn
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Sales Invoices Walk In", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Invoices Walk In", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Invoices Walk In", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesInvoiceWalkIn/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Sales Invoice Walk In";
            ViewBag.Id = id;
            ViewBag.CustomerId = 0;

            return View("~/Views/Sales/SalesInvoiceWalkIn/SalesInvoiceWalkInForm.cshtml");
        }

        public ActionResult New(int customerId = 0)
        {
            ViewBag.Id = 0;
            ViewBag.CustomerId = customerId;
            ViewBag.PageHeading = "New Sales Invoice Walk In";
            return View("~/Views/Sales/SalesInvoiceWalkIn/SalesInvoiceWalkInForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Id = id;
            ViewBag.Client = clientName;
            return View("~/Views/Sales/SalesInvoiceWalkIn/ReceiptTemplate.cshtml");
        }

    }
}
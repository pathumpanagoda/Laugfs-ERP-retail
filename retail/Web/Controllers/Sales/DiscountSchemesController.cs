using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class DiscountSchemesController : BaseController
    {
        // GET: FreeIssuesController
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Discount Schemes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Discount Schemes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Discount Schemes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/DiscountSchemes/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Discount Schemes";
            ViewBag.Id = id;

            return View("~/Views/Sales/DiscountSchemes/DiscountSchemesForm.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.Id = 0;
            ViewBag.PageHeading = "New Discount Schemes";
            return View("~/Views/Sales/DiscountSchemes/DiscountSchemesForm.cshtml");
        }
    }
}
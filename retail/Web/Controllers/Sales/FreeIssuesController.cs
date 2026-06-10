using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class FreeIssuesController : BaseController
    {
        // GET: FreeIssuesController
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Free Issues", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Free Issues", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Free Issues", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/FreeIssues/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Free Issues";
            ViewBag.Id = id;

            return View("~/Views/Sales/FreeIssues/FreeIssuesForm.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.Id = 0;
            ViewBag.PageHeading = "New Free Issues";
            return View("~/Views/Sales/FreeIssues/FreeIssuesForm.cshtml");
        }
    }
}
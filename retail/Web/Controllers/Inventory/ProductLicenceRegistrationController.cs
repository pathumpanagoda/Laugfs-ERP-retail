using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ProductLicenceRegistrationController : BaseController
    {
        // GET: ProductLicenceRegistration
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Product Licence Registration", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Product Licence Registration", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Product Licence Registration", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ProductLicenceRegistration/Index.cshtml");
        }
    }
}
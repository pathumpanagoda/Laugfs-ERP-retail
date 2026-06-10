using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class ProductDiesController : BaseController
    {
        // GET: ProductDies
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Product vs Die Mapping", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Product vs Die Mapping", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/ProductDies/Index.cshtml");
        }
    }
}
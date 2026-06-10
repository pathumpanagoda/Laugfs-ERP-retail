using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ProductHierarchyController : BaseController
    {
        // GET: ProductHierarchy
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Product Hierarchy", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Product Hierarchy", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Product Hierarchy", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ProductHierarchy/Index.cshtml");
        }
    }
}
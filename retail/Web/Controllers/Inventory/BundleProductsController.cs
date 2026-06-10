using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class BundleProductsController : BaseController
    {
        // GET: BundleProducts
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Product Conversion", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Product Conversion", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Product Conversion", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/BundleProducts/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Product Conversion";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/BundleProducts/BundleProductForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Product Conversion";
            ViewBag.Id = id;

            return View("~/Views/Inventory/BundleProducts/BundleProductForm.cshtml");
        }
    }
}
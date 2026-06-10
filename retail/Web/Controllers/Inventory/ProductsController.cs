using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ProductsController : BaseController
    {
        // GET: Products
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Products", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Products", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Products", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/Products/Index.cshtml");
        }

        public ActionResult ProductForm()
        {
            ViewBag.PageHeading = "New Item";
            ViewBag.SelectedProductId = 0;

            return View("~/Views/Inventory/Products/ProductForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Item";
            ViewBag.SelectedProductId = id;

            return View("~/Views/Inventory/Products/ProductForm.cshtml");
        }
    }
}
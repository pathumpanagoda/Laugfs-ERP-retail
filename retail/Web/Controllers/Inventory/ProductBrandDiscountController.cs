using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ProductBrandDiscountController : BaseController
    {
        // GET: StockTransfer
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Product Brand Discount", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Product Brand Discount", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Product Brand Discount", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ProductBrandDiscount/Index.cshtml");
        }
    }
}
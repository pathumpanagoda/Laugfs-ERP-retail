using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class SalesInquiriesController : BaseController    
    {
        // GET: Sales
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Sales Inquiries", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Inquiries", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Inquiries", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesInquiries/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Sales Inquiry";
            ViewBag.Id = 0;

            return View("~/Views/Sales/SalesInquiries/SalesInquiryForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Sales Inquiry";
            ViewBag.Id = id;

            return View("~/Views/Sales/SalesInquiries/SalesInquiryForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.PageHeading = "New Sales Inquiry";
            ViewBag.Id = id;

            return View("~/Views/Sales/SalesInquiries/PrintPreview.cshtml");
        }
    }
}
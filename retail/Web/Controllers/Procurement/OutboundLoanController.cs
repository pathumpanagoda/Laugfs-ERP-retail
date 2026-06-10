using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class OutboundLoanController : BaseController
    {
        // GET: OutboundLoan
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Outbound Loan Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Outbound Loan Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Outbound Loan Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/OutboundLoan/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Outbound Loan";
            ViewBag.LoanOrderId = 0;

            return View("~/Views/Procurement/OutboundLoan/OutboundLoanForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Outbound Loan";
            ViewBag.LoanOrderId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/OutboundLoan/OutboundLoanForm.cshtml");
        }
    }
}
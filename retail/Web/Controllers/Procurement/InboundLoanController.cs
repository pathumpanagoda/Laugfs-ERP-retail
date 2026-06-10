using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class InboundLoanController : BaseController
    {
        // GET: InboundLoan
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Inbound Loan Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Inbound Loan Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Inbound Loan Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/InboundLoan/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Inbound Loan";
            ViewBag.LoanOrderId = 0;

            return View("~/Views/Procurement/InboundLoan/InboundLoanForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Inbound Loan";
            ViewBag.LoanOrderId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/InboundLoan/InboundLoanForm.cshtml");
        }
    }
}
using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class PurchaseReqNotesController : BaseController
    {
        // GET: PurchaseReqNotes
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Purchase Requisition Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Purchase Requisition Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Purchase Requisition Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/PurchaseReqNotes/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Purchase Requisition Note";
            ViewBag.Id = 0;

            return View("~/Views/Procurement/PurchaseReqNotes/PRNForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Purchase Requisition Note";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/PurchaseReqNotes/PRNForm.cshtml");
        }

        public ActionResult PrintPRNReceiptPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Procurement/PurchaseReqNotes/PrintPRNReceiptPreview.cshtml");
        }

        public ActionResult View(int id, string actionType)
        {
            ViewBag.PageHeading = "View Purchase Requisition Note";
            ViewBag.ActionType = actionType;
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();
            ViewBag.IsReadOnly = true; // Add this if you need to make the form read-only
            return View("~/Views/Procurement/PurchaseReqNotes/PRNForm.cshtml");
        }

        public ActionResult ApproveReject(int id, string actionType)
        {
            ViewBag.PageHeading = "Approve/Reject Purchase Requisition Note";
            ViewBag.ActionType = actionType;
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();
            return View("~/Views/Procurement/PurchaseReqNotes/PRNForm.cshtml");
        }

        public ActionResult Print(int id, string actionType)
        {
            ViewBag.PageHeading = "Print Purchase Requisition Note";
            ViewBag.ActionType = actionType;
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();
            ViewBag.IsReadOnly = true; // Add this if you need to make the form read-only
            return View("~/Views/Procurement/PurchaseReqNotes/PRNForm.cshtml");
        }
    }
}
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Procurement
{
    public class PurchaseOrdersController : BaseController
    {
        // GET: PurchaseOrders
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            string clientName = (ConfigurationManager.AppSettings["Client"]).ToString();
            string simahAsia = ConfigurationManager.AppSettings["Supplier_SimahAsiaCode"] != null ? (ConfigurationManager.AppSettings["Supplier_SimahAsiaCode"]).ToString() : "0";
            string sesdermaLaboratories = ConfigurationManager.AppSettings["Supplier_SesdermaLaboratoriesCode"] != null ? (ConfigurationManager.AppSettings["Supplier_SesdermaLaboratoriesCode"]).ToString() : "0";

            ViewBag.Client = clientName;
            ViewBag.SimahAsia = simahAsia;
            ViewBag.SesdermaLaboratories = sesdermaLaboratories;

            ViewBag.Error = "-1";

            return View("~/Views/Procurement/PurchaseOrders/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Procurement/PurchaseOrders/Approval.cshtml");
        }

        public ActionResult Edit(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Edit Purchase Order";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Procurement/PurchaseOrders/PurchaseOrderForm.cshtml");
        }

        public ActionResult View(int id, string actionType)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "View Purchase Order";
            ViewBag.ActionType = actionType;
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();
            ViewBag.IsReadOnly = true; // Add this if you need to make the form read-only

            return View("~/Views/Procurement/PurchaseOrders/PurchaseOrderForm.cshtml");
        }

        public ActionResult ApproveReject(int id, string actionType)
        {
            ViewBag.PageHeading = "Approve/Reject Purchase Order";
            ViewBag.ActionType = actionType;
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();
            return View("~/Views/Procurement/PurchaseOrders/PurchaseOrderForm.cshtml");
        }

        public ActionResult Print(int id, string actionType)
        {
            ViewBag.PageHeading = "Print Purchase Order";
            ViewBag.ActionType = actionType;
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();
            ViewBag.IsReadOnly = true; // Add this if you need to make the form read-only
            return View("~/Views/Procurement/PurchaseOrders/PurchaseOrderForm.cshtml");
        }

        public ActionResult New()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "New Purchase Order";
            ViewBag.Id = 0;

            return View("~/Views/Procurement/PurchaseOrders/CreatePurchaseOrder.cshtml");
        }

        public ActionResult UploadDocumentSave(TransactionDocumentViewModel viewModel)
        {
            ViewBag.CanCreate = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Purchase Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            try
            {
                viewModel.DocTypeEnum = (int)TransactionDocumentViewModel.DocumentType.PurchaseOrderDocument;
                viewModel.FileNames = new List<string>();

                foreach (var file in viewModel.Files)
                {
                    if (file != null)
                    {
                        string fileName = Path.GetFileName(file.FileName);
                        string fileExtention = Path.GetExtension(fileName);
                        fileName = DateTime.Now.Ticks + fileExtention;

                        string path = Path.Combine(Server.MapPath("~/assets/transRefDocs"), fileName);

                        file.SaveAs(path);

                        viewModel.FileNames.Add(fileName);
                    }
                    else
                        throw new Exception("Please select files to upload.");
                }
                viewModel.Files = null;


                var json = JsonConvert.SerializeObject(viewModel, Formatting.Indented);

                using (var client = new HttpClient())
                {
                    string serviceURL = ConfigurationManager.AppSettings["ServiceUrl"];
                    client.BaseAddress = new Uri(serviceURL);

                    string token = ViewBag.AccessToken.Substring(7);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                    //HTTP POST
                    var responseTask = client.PostAsync("Common/DocumentUpload", content);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Server error. Please contact administrator.");
                    }
                }

                ViewBag.Error = "0";

                return View("~/Views/Procurement/PurchaseOrders/Index.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "1";
                ViewBag.Message = ex.Message;

                return View("~/Views/Procurement/PurchaseOrders/Index.cshtml", viewModel);
            }


        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Procurement/PurchaseOrders/PrintPreview.cshtml");
        }

        public ActionResult PrintFinalReceiptPreview(int id, string supplierCode)
        {
            string simahAsia = ConfigurationManager.AppSettings["Supplier_SimahAsiaCode"] != null ? (ConfigurationManager.AppSettings["Supplier_SimahAsiaCode"]).ToString() : "0";
            string sesdermaLaboratories = ConfigurationManager.AppSettings["Supplier_SesdermaLaboratoriesCode"] != null ? (ConfigurationManager.AppSettings["Supplier_SesdermaLaboratoriesCode"]).ToString() : "0";


            ViewBag.Id = id;
            ViewBag.SupplierCode = supplierCode;
            ViewBag.SimahAsia = simahAsia;
            ViewBag.SesdermaLaboratories = sesdermaLaboratories;

            return View("~/Views/Procurement/PurchaseOrders/PrintFinalReceiptPreview.cshtml");
        }

        public ActionResult PrintPurchaseOrder_SimahAsia(int id)
        {
            ViewBag.Id = id;
            return View("~/Views/Procurement/PurchaseOrders/PrintPurchaseOrder_SimahAsia.cshtml");
        }

        public ActionResult PrintPurchaseOrder_SesdermaLaboratories(int id)
        {
            ViewBag.Id = id;
            return View("~/Views/Procurement/PurchaseOrders/PrintPurchaseOrder_SesdermaLaboratories.cshtml");
        }
    }
}
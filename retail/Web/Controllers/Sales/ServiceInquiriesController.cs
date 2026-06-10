using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Configuration;
using System.IO;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using System.Net.Http;
using Web.Models;
using System.Text;

namespace Web.Controllers.Sales
{
    public class ServiceInquiriesController : BaseController 
    {
        // GET: Sales
        public ActionResult Index()
        {
            TransactionDocumentViewModel viewModel = new TransactionDocumentViewModel();
            ViewBag.CanCreate = IsPermissionAssigned("Service Inquiries", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Inquiries", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Inquiries", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.Error = "-1";
            return View("~/Views/Sales/ServiceInquiries/Index.cshtml", viewModel);
        }

        public ActionResult New(int customerId = 0)
        {
            ViewBag.PageHeading = "New Service Inquiry";
            ViewBag.Id = 0;
            ViewBag.CustomerId = customerId;

            return View("~/Views/Sales/ServiceInquiries/ServiceInquiryForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Service Inquiry";
            ViewBag.Id = id;

            ViewBag.CustomerId = 0;

            return View("~/Views/Sales/ServiceInquiries/ServiceInquiryForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Sales/ServiceInquiries/PrintPreview.cshtml");
        }

        public ActionResult UploadDocumentSave(TransactionDocumentViewModel viewModel)
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Inquiries", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Inquiries", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Inquiries", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            try
            {
                viewModel.DocTypeEnum = (int)TransactionDocumentViewModel.DocumentType.ServiceInquiryDocument;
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
                return View("~/Views/Sales/ServiceInquiries/Index.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "1";
                ViewBag.Message = ex.Message;
                return View("~/Views/Sales/ServiceInquiries/Index.cshtml", viewModel);
            }


        }
    }
}
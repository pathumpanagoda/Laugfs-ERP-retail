using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Web.Auth;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Administration
{
    public class OrganizationController : BaseController
    {
        // GET: Organization
        public ActionResult Index()
        {
            ViewBag.Error = "-1";

            return View("~/Views/Administration/Organization/Index.cshtml");
        }

        public ActionResult UploadDocumentSave(TransactionDocumentViewModel viewModel)
        {
            ViewBag.TransactionId = viewModel.TransactionId;

            try
            {
                viewModel.DocTypeEnum = (int)TransactionDocumentViewModel.DocumentType.SupplierDocument;
                viewModel.FileNames = new List<string>();

                foreach (var file in viewModel.Files)
                {
                    if (file != null)
                    {
                        string fileName = Path.GetFileName(file.FileName);
                        string fileExtention = Path.GetExtension(fileName);
                        fileName = DateTime.Now.Ticks + fileExtention;

                        string path = Path.Combine(Server.MapPath("~/assets/companyLogo"), fileName);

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
                    var responseTask = client.PostAsync("Common/DocumentUpload/CompanyLogoUploadFiles", content);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Server error. Please contact administrator.");
                    }
                }

                ViewBag.Error = "0";

                return View("~/Views/Administration/Organization/Index.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "1";
                ViewBag.Message = ex.Message;

                return View("~/Views/Administration/Organization/Index.cshtml", viewModel);
            }


        }
    }
}
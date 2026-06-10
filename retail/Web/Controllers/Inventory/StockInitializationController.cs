using ExcelDataReader;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Inventory
{
    public class StockIntializationsController : BaseController  
    {
        public object JSONConvert { get; private set; }

        //// GET: StockTake
        //public ActionResult Index()
        //{
        //    ViewBag.CanCreate = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
        //    ViewBag.CanUpdate = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
        //    ViewBag.CanDelete = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

        //    return View("~/Views/Inventory/StockTakes/Index.cshtml");
        //}

        //public ActionResult Approval()
        //{
        //    ViewBag.CanCreate = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
        //    ViewBag.CanUpdate = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
        //    ViewBag.CanDelete = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
        //    ViewBag.CanApprove = IsPermissionAssigned("Stock Takes", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

        //    return View("~/Views/Inventory/StockTakes/Approval.cshtml");
        //}

        //public ActionResult Upload()  
        //{
        //    ViewBag.PageHeading = "Upload Stock Take";
        //    ViewBag.Id = 0;
        //    ViewBag.WarehouseId = 0;

        //    return View("~/Views/Inventory/StockTakes/StockTakeForm.cshtml");
        //}


        // GET: StockTake
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockIntializations/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Stock Intializations", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Inventory/StockIntializations/Approval.cshtml");
        }
        public ActionResult Upload()
        {
            ViewBag.PageHeading = "Stock Intialization";
            ViewBag.Id = 0;
            ViewBag.WarehouseId = 0;

            return View("~/Views/Inventory/StockIntializations/StockIntializationForm.cshtml");
        }

        public ActionResult DownloadCurrentStockXlsx(int companyId, int warehouseId)  
        {
            byte[] fileContents;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("StockLines");

                #region Header row
                worksheet.Cells[1, 1].Value = "ProductCode";               
                worksheet.Cells[1, 2].Value = "ProductName";
                worksheet.Cells[1, 3].Value = "WarehouseName";
                worksheet.Cells[1, 4].Value = "LotNumber";
                worksheet.Cells[1, 5].Value = "BatchNumber";
                worksheet.Cells[1, 6].Value = "SerialNumber";
                worksheet.Cells[1, 7].Value = "UnitCost";
                worksheet.Cells[1, 8].Value = "UnitOfMeasure";
                worksheet.Cells[1, 9].Value = "AllocatedQuantity";
                worksheet.Cells[1, 10].Value = "OnHandQuantity";
                worksheet.Cells[1, 11].Value = "PhysicalQuantity";
                worksheet.Cells[1, 12].Value = "Remarks";
                worksheet.Cells[1, 1, 1, 12].Style.Font.Bold = true;
                #endregion                

                IEnumerable<WarehouseProductsViewModel> warehouseProducts = null;  

                using (var client = new HttpClient())
                {
                    string serviceURL = ConfigurationManager.AppSettings["ServiceUrl"];
                    client.BaseAddress = new Uri(serviceURL);
                    //HTTP GET
                    var responseTask = client.GetAsync("Inventory/WarehouseProducts/WithOnHandQuantity/" + warehouseId + "/company/" + companyId);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<IList<WarehouseProductsViewModel>>();
                        readTask.Wait();

                        warehouseProducts = readTask.Result;
                    }
                    else //web api sent error response 
                    {
                        //log response status here..

                        warehouseProducts = Enumerable.Empty<WarehouseProductsViewModel>();

                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }

                    var i = 2;
                    foreach (var warehouseProduct in warehouseProducts)
                    {
                        #region other rows
                        worksheet.Cells[i, 1].Value = warehouseProduct.ProductCode;// "ProductCode";
                        worksheet.Cells[i, 2].Value = warehouseProduct.ProductName;// "ProductName";
                        worksheet.Cells[i, 3].Value = warehouseProduct.WarehouseName;// "WarehouseName";
                        worksheet.Cells[i, 4].Value = warehouseProduct.LotNumber;// "LotNumber";
                        worksheet.Cells[i, 5].Value = warehouseProduct.BatchNumber;// "BatchNumber";
                        worksheet.Cells[i, 6].Value = warehouseProduct.SerialNumber;//  "SerialNumber";
                        worksheet.Cells[i, 7].Value = warehouseProduct.UnitCost; // "UnitCost";
                        worksheet.Cells[i, 8].Value = warehouseProduct.UnitOfMeasure1; // "UnitOfMeasure";
                        worksheet.Cells[i, 9].Value = warehouseProduct.AllocatedQuantity; // "AllocatedQuantity";
                        worksheet.Cells[i, 10].Value = warehouseProduct.OnHandQuantity; // "OnHandQuantity";
                        worksheet.Cells[i, 11].Value = String.Empty; // "PhysicalQuantity";
                        worksheet.Cells[i, 12].Value = String.Empty; // "Remarks";
                        i++;
                        #endregion

                    }
                }

                fileContents = package.GetAsByteArray();
            }

            if (fileContents == null || fileContents.Length == 0 )
            {
                return HttpNotFound();
            }

            return File(
                fileContents : fileContents,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: "Stock_" + warehouseId + "_" + DateTime.Now.Ticks + ".xlsx"
                );
        }

        [HttpPost]
        public ActionResult UploadSave(HttpPostedFileBase file)
        {           
            try
            {
                int userId = 0;
                int warehouseId = 0;
                var warehouse = HttpContext.Request.Form.Get("cmbWarehouse");
                var user = HttpContext.Request.Form.Get("hiddenCreatedUserId");
                
                int.TryParse(warehouse, out warehouseId);
                int.TryParse(user, out userId);

                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string fileExtention = Path.GetExtension(fileName);
                    if (!fileExtention.Equals(".xlsx") && !fileExtention.Equals(".xls"))
                        throw new Exception("Invalid file type.");

                    fileName = "Stock" + DateTime.Now.Ticks + fileExtention;

                    string path = Path.Combine(Server.MapPath("~/uploadfiles"), fileName);
                    file.SaveAs(path);

                    DataSet dataSet = null;
                    string json = null;

                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        IExcelDataReader reader = ExcelReaderFactory.CreateOpenXmlReader(stream);

                        dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });

                        List<WarehouseProductsViewModel> vmList = new List<WarehouseProductsViewModel>();

                        foreach (DataRow dataRow in dataSet.Tables[0].Rows)
                        {
                            decimal unitCost = 0;
                            int allocatedQuantity = 0; int OnHandQuantity = 0; int physicalQuantity = 0;  

                            WarehouseProductsViewModel vm = new WarehouseProductsViewModel();

                            for (int colIndex = 0; colIndex <= 11; colIndex++)
                            {
                                object obj = dataRow[colIndex];
                                if (obj != null && !String.IsNullOrEmpty(obj.ToString()))
                                {
                                    if (colIndex == 0)
                                    {
                                        vm.ProductCode = obj.ToString();
                                    }
                                    else if (colIndex == 1)
                                    {
                                        vm.ProductName = obj.ToString();
                                    }
                                    else if (colIndex == 2)
                                    {
                                        vm.WarehouseName = obj.ToString();
                                    }
                                    else if (colIndex == 3)
                                    {
                                        vm.LotNumber = obj.ToString();
                                    }
                                    else if (colIndex == 4)
                                    {
                                        vm.BatchNumber = obj.ToString();
                                    }
                                    else if (colIndex == 5)
                                    {
                                        vm.SerialNumber = obj.ToString();
                                    }
                                    else if (colIndex == 6)
                                    {
                                        string stUnitCost = obj.ToString().Replace(",", "");
                                        decimal.TryParse(stUnitCost, out unitCost);
                                        vm.UnitCost = unitCost;
                                    }
                                    else if (colIndex == 7)
                                    {
                                        vm.UnitOfMeasure1 = obj.ToString();
                                    }
                                    else if (colIndex == 8)
                                    {
                                        string stAllocatedQuantity = obj.ToString().Replace(",", "");
                                        int.TryParse(stAllocatedQuantity, out allocatedQuantity);
                                        vm.AllocatedQuantity = allocatedQuantity;
                                    }
                                    else if (colIndex == 9)
                                    {
                                        string stOnHandQuantity = obj.ToString().Replace(",", "");
                                        int.TryParse(stOnHandQuantity, out OnHandQuantity);
                                        vm.OnHandQuantity = OnHandQuantity;
                                    }
                                    else if (colIndex == 10)
                                    {
                                        string stPhysicalQuantity = obj.ToString().Replace(",", "");
                                        int.TryParse(stPhysicalQuantity, out physicalQuantity);
                                        vm.PhysicalQuantity = physicalQuantity;
                                    }
                                    else if (colIndex == 11)
                                    {
                                        vm.Remarks = obj.ToString();
                                    }
                                }
                            }
                            vm.ModifiedUserId = userId;
                            vm.WarehouseId = warehouseId;
                            vmList.Add(vm);
                        }
                        json = JsonConvert.SerializeObject(vmList, Formatting.Indented);
                    }

                    using (var client = new HttpClient())
                    {
                        string serviceURL = ConfigurationManager.AppSettings["ServiceUrl"];
                        client.BaseAddress = new Uri(serviceURL);
                        
                        string token = ViewBag.AccessToken.Substring(7);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                                               
                        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                        //HTTP POST
                        var responseTask = client.PostAsync("Inventory/StockTakes/Upload" , content);
                        responseTask.Wait();

                        var result = responseTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            var readTask = result.Content.ReadAsAsync<IList<WarehouseProductsViewModel>>();
                            readTask.Wait();
                        }
                        else //web api sent error response 
                        {
                            //log response status here..
                            ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                        }
                    }
                }
                else
                    throw new Exception("Please select a file.");

                ViewBag.Error = "0";
                ViewBag.WarehouseId = warehouseId;
                ViewBag.PageHeading = "Stock Intializations";
                ViewBag.PageHeading = "Stock Intializations";

                return View("~/Views/Inventory/StockTakes/StockIntializationsForm.cshtml");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
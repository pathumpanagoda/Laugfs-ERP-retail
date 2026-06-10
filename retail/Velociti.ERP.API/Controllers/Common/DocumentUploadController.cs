using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Common;
using System.Linq;
using System;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.API.Controllers.Common
{
    [Route("api/Common/[controller]")]
    [Authorize]
    [ApiController]
    public class DocumentUploadController : ControllerBase
    {
        private IDocumentUploadService _documentUploadService;
        private readonly ICompanyService _companyService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public DocumentUploadController(IConfiguration config, IDocumentUploadService documentUploadService, ICompanyService companyService
            , IWebHostEnvironment hostingEnvironment)
        {
            _documentUploadService = documentUploadService;
            _companyService = companyService;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        [Route("TransactionDocs/{typeEnum}/company/{companyId}/{transactionId}")]
        public async Task<IActionResult> GetAll(int typeEnum, int companyId, int transactionId)
        {
            var result = await _documentUploadService.GetAsync(transactionId, companyId, typeEnum);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> UploadAsync(TransactionDocuments documents)
        {
            await this._documentUploadService.SaveAsync(documents, documents.CreatedUserId.Value, documents.CompanyId);

            return Ok();
        }

        [HttpDelete]
        [Route("DeleteFile/{fileName}/company/{companyId}")]
        public async Task<IActionResult> DeleteFile(string fileName, int companyId)
        {
            if (!string.IsNullOrEmpty(fileName))
            {
                await this._companyService.DeleteFileNamesAsync(fileName, companyId);
            }
            return Ok();
        }

        [HttpPost]
        [Route("CompanyLogoUploadFiles")]
        public async Task<IActionResult> CompanyLogoUploadFilesAsync(TransactionDocuments documents)
        {
            await this._companyService.UpdateFileNamesAsync(documents.FileNames, documents.CompanyId);

            return Ok();
        }

        [HttpGet]
        [Route("CompanyLogoImages/{companyId}")]
        public async Task<IActionResult> GetCompanyLogoImages(int companyId)
        {
            var result = await _companyService.GetByIdAsync(companyId);

            var list = new List<TransactionDocuments>();

            if (result != null)
            {
                if (result.FilePath1 != null)
                {
                    var td = new TransactionDocuments
                    {
                        TransactionDocumentId = 1,
                        FileName = result.FilePath1
                    };

                    list.Add(td);
                }
                if (result.FilePath2 != null)
                {
                    var td = new TransactionDocuments
                    {
                        TransactionDocumentId = 2,
                        FileName = result.FilePath2
                    };

                    list.Add(td);
                }
                if (result.FilePath3 != null)
                {
                    var td = new TransactionDocuments
                    {
                        TransactionDocumentId = 3,
                        FileName = result.FilePath3
                    };

                    list.Add(td);
                }
            }

            return Ok(list);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _documentUploadService.DeleteAsync(id);

            return Ok();
        }
    }
}
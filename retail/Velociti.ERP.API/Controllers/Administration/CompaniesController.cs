using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Retail.ERP.Channel.Sql.Services.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;
//test
namespace Retail.ERP.API.Controllers.Administration
{
    [Route("api/Administration/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] Company company)
        {
            try
            {
                if (company == null)
                {
                    return BadRequest(new { message = "Company object is null. Ensure you are sending a valid JSON body." });
                }

                if (string.IsNullOrEmpty(company.CompanyName) || string.IsNullOrEmpty(company.CompanyCode))
                {
                    return BadRequest(new { message = "Company Name and Company Code are required." });
                }

                // Debugging: Check if _companyService is null
                if (_companyService == null)
                {
                    return StatusCode(500, new { message = "Company service is not initialized. Check your dependency injection." });
                }

                // Debugging: Check if method returns null
                var newCompany = await _companyService.NewCompanyAsync(company.CompanyName, company.CompanyCode,company.SubGroupId);
                if (newCompany == null)
                {
                    return StatusCode(500, new { message = "Company creation failed inside the service layer." });
                }

                return Ok(new
                {
                    success = true,
                    message = "Company created successfully",
                    data = newCompany
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", error = ex.ToString() });
            }
        }

        [HttpGet]
        public async Task<ActionResult<Response<User>>> GetAll()
        {
            return Ok(await _companyService.GetAllAsync());
        }

    }
}

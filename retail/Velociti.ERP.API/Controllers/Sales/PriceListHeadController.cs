using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retail.ERP.Domain.Services.Common;
using Retail.ERP.Domain.Services.Sales;

namespace Retail.ERP.API.Controllers.Sales
{
    [Route("api/Sales/[controller]")]
    [Authorize]
    [ApiController]
    public class PriceListHeadController : ControllerBase
    {
        private readonly IPriceListHeadService _priceListHeadService;

        public PriceListHeadController(IPriceListHeadService priceListHeadService)
        {
            _priceListHeadService = priceListHeadService;
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("ShortList/company/{companyId}")]
        public async Task<IActionResult> GetShortList(int companyId)
        {
            var result = await _priceListHeadService.GetShortListAsync(companyId);

            return Ok(result.Data);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.API.Controllers.Inventory
{
    [Route("api/Inventory/[controller]")]
    [Authorize]
    [ApiController]  
    public class StockAdjustmentLinesController : ControllerBase
    {
        private readonly IStockAdjustmentLineService _stockAdjustmentLineService;  

        public StockAdjustmentLinesController(IStockAdjustmentLineService stockAdjustmentLineService)        
        {
            _stockAdjustmentLineService = stockAdjustmentLineService;
        }

        [HttpGet]
        [Route("{stockAdjustmentId}/company/{companyId}")]
        public async Task<IActionResult> Get(int stockAdjustmentId, int companyId)
        {
            return Ok(await _stockAdjustmentLineService.GetAsync(stockAdjustmentId, companyId));
        }

        [HttpPost]
        [Route("{warehouseProductId}/company/{companyId}/Warehouse/{warehouseId}")]
        public async Task<IActionResult> GetStockAdjustmentLine(int warehouseProductId, int companyId, int warehouseId, [FromBody]StockAdjustmentLine stockAdjustmentLine)  
        {
            return Ok(await _stockAdjustmentLineService.AddStockAdjustmentLineAsync(warehouseProductId, companyId, warehouseId, stockAdjustmentLine));
        }
    }
}
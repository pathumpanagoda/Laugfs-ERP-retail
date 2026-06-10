using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.API.Controllers.Inventory
{
    [Route("api/Inventory/[controller]")]
    [Authorize]
    [ApiController]
    public class InternalOrdersController : ControllerBase
    {
        private readonly IInternalOrderService _internalOrderService;

        public InternalOrdersController(IInternalOrderService internalOrderService)
        {
            _internalOrderService = internalOrderService;
        }

        [HttpGet]
        [Route("Single/{internalOrderId}")]
        public async Task<IActionResult> FindById(int internalOrderId)
        {
            return Ok(await _internalOrderService.FindByIdAsync(internalOrderId));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return Ok(await _internalOrderService.GetAllAsync(companyId, userId, startDate, endDate));
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody]InternalOrder internalOrder)
        {
            if (internalOrder.ExpectedDate < internalOrder.DocDate)
                return BadRequest("Expected date cannot be less than request date.");

            await _internalOrderService.SaveAsync(internalOrder);

            return Ok();
        }

        [HttpDelete]
        [Route("{internalOrderId}/User/{userId}")]
        public async Task<IActionResult> Cancel(int internalOrderId, int userId)
        {
            await _internalOrderService.CancelAsync(internalOrderId, userId);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody]InternalOrder internalOrder)
        {
            switch (internalOrder.Action)
            {
                case "submit": await _internalOrderService.SubmitAsync(internalOrder.InternalOrderId, internalOrder.ModifiedUserId.Value); break;
                case "convert": await _internalOrderService.ConvertAsync(internalOrder.InternalOrderId, internalOrder.ModifiedUserId.Value); break;
            }

            return Ok();
        }
    }
}
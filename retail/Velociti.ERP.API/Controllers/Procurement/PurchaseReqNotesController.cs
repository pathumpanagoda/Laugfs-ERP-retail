using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.API.Controllers.Procurement
{
    [Route("api/Procurement/[controller]")]
    [Authorize]
    [ApiController]
    public class PurchaseReqNotesController : ControllerBase
    {
        private readonly IPurchaseRequisitionNoteService _purchaseRequisitionNoteService;
        private readonly ILogger<PurchaseReqNotesController> _logger;

        public PurchaseReqNotesController(IPurchaseRequisitionNoteService purchaseRequisitionNoteService, ILogger<PurchaseReqNotesController> logger)
        {
            _purchaseRequisitionNoteService = purchaseRequisitionNoteService;
            _logger = logger;
        }

        [HttpGet]
        [Route("Single/{purchaseRequisitionNoteId}")]
        public async Task<IActionResult> FindById(int purchaseRequisitionNoteId)
        {
            var result = await _purchaseRequisitionNoteService.FindByIdAsync(purchaseRequisitionNoteId);

            if (result == null)
                return NotFound($"Purchase Requisition Note with ID {purchaseRequisitionNoteId} not found.");

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            try
            {
                return Ok(await _purchaseRequisitionNoteService.GetAllAsync(companyId, userId, startDate, endDate));
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, ex.Message);
            }

            return Ok();
            
        }

        [HttpPost]
        [Route("PurchaseRequisitionNoteLine")]
        public async Task<IActionResult> GetPurchaseRequisitionNoteLine([FromBody] PurchaseRequisitionNoteLine purchaseRequisitionNoteLine)
        {
            try
            {
                if (purchaseRequisitionNoteLine == null)
                    return BadRequest("Purchase Requisition Line data is missing.");

                var result = await _purchaseRequisitionNoteService.AddPurchaseRequisitionNoteLineAsync(purchaseRequisitionNoteLine);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Optional: log the exception here
                return StatusCode(500, ex.Message); // Or use a generic message in production
            }
        }


        [HttpPost]
        public async Task<IActionResult> Save([FromBody]PurchaseRequisitionNote purchaseRequisitionNote)
        {
            await _purchaseRequisitionNoteService.SaveAsync(purchaseRequisitionNote);

            return Ok();
        }

        [HttpDelete]
        [Route("{purchaseRequisitionNoteId}/User/{userId}")]
        public async Task<IActionResult> Cancel(int purchaseRequisitionNoteId, int userId, [FromQuery] string remarks = null)
        {
            await _purchaseRequisitionNoteService.CancelAsync(purchaseRequisitionNoteId, userId, remarks);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody]PurchaseRequisitionNote purchaseRequisitionNote)
        {
            switch (purchaseRequisitionNote.Action)
            {
                case "submit": await _purchaseRequisitionNoteService.SubmitAsync(purchaseRequisitionNote.PurchaseRequisitionNoteId, purchaseRequisitionNote.ModifiedUserId.Value); break;
                case "reverse": await _purchaseRequisitionNoteService.ReverseAsync(purchaseRequisitionNote.PurchaseRequisitionNoteId, purchaseRequisitionNote.ModifiedUserId.Value); break;
            }

            return Ok();
        }
    }
}
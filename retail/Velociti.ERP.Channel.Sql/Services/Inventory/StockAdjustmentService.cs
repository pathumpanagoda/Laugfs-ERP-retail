using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockAdjustmentService : IStockAdjustmentService
    {
        private readonly IStockAdjustmentsRepository _stockAdjustmentsRepository;
        private readonly ISupportDataRepository _supportDataRepository;
        private readonly IMapper _mapper;

        public StockAdjustmentService(IStockAdjustmentsRepository stockAdjustmentrRepository
                                     , ISupportDataRepository supportDataRepository
                                     , IMapper mapper)
        {
            _stockAdjustmentsRepository = stockAdjustmentrRepository;
            _supportDataRepository = supportDataRepository;
            _mapper = mapper;
        }

        public async Task<StockAdjustment> FindByIdAsync(int id)
        {
            var item = await _stockAdjustmentsRepository.FindByIdAsync(id);

            StockAdjustment stockAdjustment = new StockAdjustment();
            stockAdjustment.StockAdjustmentId = item.StockAdjustmentId;
            stockAdjustment.CompanyId = item.CompanyId;
            stockAdjustment.DocNumber = item.DocNumber;
            stockAdjustment.DocDate = item.DocDate;
            stockAdjustment.StatusEnum = item.StatusEnum;
            stockAdjustment.WarehouseId = item.WarehouseId;
            stockAdjustment.CreationDate = item.CreationDate;
            stockAdjustment.SubmittedDate = item.SubmittedDate;
            stockAdjustment.ExpiryDate = item.ExpiryDate;
            stockAdjustment.ReasonId = item.ReasonId;
            stockAdjustment.CreatedUserId = item.CreatedUserId;
            stockAdjustment.ModifiedUserId = item.ModifiedUserId;

            List<StockAdjustmentLine> list = new List<StockAdjustmentLine>();

            foreach (var line in item.StockAdjustmentLines)
            {
                StockAdjustmentLine stockAdjustmentLine = new StockAdjustmentLine();
                stockAdjustmentLine.StockAdjustmentLineId = line.StockAdjustmentLineId;
                stockAdjustmentLine.StockAdjustmentId = line.StockAdjustmentId;
                stockAdjustmentLine.ProductId = line.ProductId;
                stockAdjustmentLine.SerialNumber = line.SerialNumber;
                stockAdjustmentLine.BatchNumber = line.BatchNumber;
                stockAdjustmentLine.UnitOfMeasureId = line.UnitOfMeasureId;
                stockAdjustmentLine.AllocatedQuantity = line.AllocatedQuantity;
                stockAdjustmentLine.OnHandQuantity = line.OnHandQuantity;
                stockAdjustmentLine.AdjustmentQuantity = line.AdjustmentQuantity;
                stockAdjustmentLine.CreationDate = line.CreationDate;
                stockAdjustmentLine.CreatedUserId = line.CreatedUserId;
                stockAdjustmentLine.ExpiryDate = line.ExpiryDate;
                stockAdjustmentLine.ModifiedUserId = line.ModifiedUserId;

                list.Add(stockAdjustmentLine);
            }

            stockAdjustment.StockAdjustmentLines = list;

            return stockAdjustment;
        }

        public async Task<IEnumerable<StockAdjustment>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _stockAdjustmentsRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(StockAdjustment stockAdjustment)
        {
            Model.StockAdjustment dataItem = _mapper.Map<Model.StockAdjustment>(stockAdjustment);

            await _stockAdjustmentsRepository.SaveAsync(dataItem);
        }

        public async Task CancelAsync(int stockAdjustmentId, int modifiedUserId)
        {
            await _stockAdjustmentsRepository.CancelAsync(stockAdjustmentId, modifiedUserId);
        }

        public async Task SubmitAsync(int stockAdjustmentId, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            Model.StockAdjustment stockAdjustment = await _stockAdjustmentsRepository.FindByIdAsync(stockAdjustmentId);
            string reason = String.Empty;
            if(stockAdjustment != null && stockAdjustment.ReasonId != null)
            {
                var reasons = await _supportDataRepository.FindByIdAsync((int)stockAdjustment.ReasonId);
                if(reasons != null)
                {
                    reason = reasons.SupportDataDescription;
                }
            }

            if (stockAdjustment.StatusEnum == (byte)StockAdjustment.Status.Submitted)
                return;

            // Inventory Adjustment

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (generalLedgerLines.Count > 0)
            {
                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");
            }

            stockAdjustment.ModifiedUserId = modifiedUserId;

            await _stockAdjustmentsRepository.SubmitAsync(stockAdjustment);

            transactionScope.Complete();
        }

        private IEnumerable<Model.GeneralLedgerLine> GetProductCategoryLedgerLines(IEnumerable<Model.StockAdjustmentLine> stockAdjustmentLines, Model.AccountMappingLine accountMappingLine)
        {
            var productCategoryLedgerLines = new List<Model.GeneralLedgerLine>();

            foreach (Model.StockAdjustmentLine stockAdjustmentLine in stockAdjustmentLines)
            {
                decimal originalAmount = (stockAdjustmentLine.AdjustmentQuantity ?? 0) * (stockAdjustmentLine.UnitCost ?? 0);

                //if (originalAmount < 0)
                //    originalAmount = originalAmount * -1;
                
            }

            return productCategoryLedgerLines;
        }

        public async Task SendForApprovalAsync(int stockAdjustmentId, int companyId, int userId)
        {
            await _stockAdjustmentsRepository.SendForApprovalAsync(stockAdjustmentId, companyId, userId);
        }

        public async Task<IEnumerable<StockAdjustment>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _stockAdjustmentsRepository.GetForApprovalAsync(companyId, userId, startDate, endDate);
        }

        public async Task UpdateWorkFlowStatusAsync(StockAdjustment stockAdjustment)
        {
            await _stockAdjustmentsRepository.UpdateWorkFlowStatusAsync(stockAdjustment.StockAdjustmentId
                , stockAdjustment.TxnWorkFlowId.Value
                , stockAdjustment.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)stockAdjustment.StatusEnum
                , stockAdjustment.ModifiedUserId.Value);
        }
    }
}

using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockAllocationService : IStockAllocationService
    {
        private readonly IMapper _mapper;
        private readonly IMaterialRequisitionNoteLinesRepository _materialRequisitionNoteLinesRepository;
        private readonly IStockTransferLineRepository _stockTransferLineRepository;
        private readonly IInboundLoanLineRepository _inboundLoanLineRepository;
        private readonly IStockAllocationsRepository _stockAllocationsRepository;


        public async Task<IEnumerable<StockAllocationLine>> GetTxnLinesForAllocationManager(int companyId)
        {
            var txnLines = new List<StockAllocationLine>();


            var mrnLines = await _materialRequisitionNoteLinesRepository.GetForStockAllocationAsync(companyId);
            txnLines.AddRange(mrnLines);

            var stockTransferLines = await _stockTransferLineRepository.GetForStockAllocationAsync(companyId);
            txnLines.AddRange(stockTransferLines);

            var inboundOrderLines = await _inboundLoanLineRepository.GetForStockAllocationAsync(companyId);
            txnLines.AddRange(inboundOrderLines);

            return txnLines;
        }

        public async Task AllocateStockAsync(StockAllocation stockAllocation)
        {
            await _stockAllocationsRepository.AllocateStockAsync(_mapper.Map<Model.StockAllocation>(stockAllocation));
        }

        public async Task DeallocateStockAsync(List<StockAllocation> stockAllocations)
        {
            await _stockAllocationsRepository.DeallocateStockAsync(_mapper.Map<List<Model.StockAllocation>>(stockAllocations));
        }
    }
}

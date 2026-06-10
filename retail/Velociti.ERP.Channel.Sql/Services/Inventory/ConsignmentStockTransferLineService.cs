using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
   public class ConsignmentStockTransferLineService : IConsignmentStockTransferLineService
    {
        private readonly IConsignmentStockTransferLineRepository _consignmentStockTransferLineRepository;
        private readonly IMapper _mapper;

        public ConsignmentStockTransferLineService(IConsignmentStockTransferLineRepository consignmentStockTransferLineRepository, IMapper mapper)
        {
            this._consignmentStockTransferLineRepository = consignmentStockTransferLineRepository;
            this._mapper = mapper;
        }
        public async Task<IEnumerable<ConsignmentStockTransferLine>> GetAsync(int stockTransferId, int companyId)
        {
            IEnumerable<Model.ConsignmentStockTransferLine> list = await this._consignmentStockTransferLineRepository.GetAsync(stockTransferId, companyId);
            IEnumerable<ConsignmentStockTransferLine> lines = _mapper.Map<IEnumerable<ConsignmentStockTransferLine>>(list);
            return lines;
        }

        public async Task<IEnumerable<ConsignmentStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId)
        {
            return await this._consignmentStockTransferLineRepository.GetLineDetailsAsync(stockTransferLineId);
        }
        public async Task<IEnumerable<ConsignmentStockTransferLine>> LoadProducts(int consignmentStockTransferId)
        {
            return await this._consignmentStockTransferLineRepository.LoadProducts(consignmentStockTransferId);
        }
        public async Task<IEnumerable<ConsignmentPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId)
        {
            return await this._consignmentStockTransferLineRepository.LoadPOLines(consignmentStockTransferId);
        }
        public async Task SaveAsync(IEnumerable<ConsignmentStockTransferLine> stockTransferLines, int stockTransferId)
        {
            await this._consignmentStockTransferLineRepository.SaveAsync(stockTransferLines, stockTransferId);
        }
    }
}

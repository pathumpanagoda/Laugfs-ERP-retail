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
   public class HOReturnStockTransferLineService : IHOReturnStockTransferLineService
    {
        private readonly IHOReturnStockTransferLineRepository _hoReturnStockTransferLineRepository;
        private readonly IMapper _mapper;

        public HOReturnStockTransferLineService(IHOReturnStockTransferLineRepository hoReturnStockTransferLineRepository, IMapper mapper)
        {
            this._hoReturnStockTransferLineRepository = hoReturnStockTransferLineRepository;
            this._mapper = mapper;
        }
        public async Task<IEnumerable<HOReturnStockTransferLine>> GetAsync(int stockTransferId, int companyId)
        {
            IEnumerable<Model.HoreturnStockTransferLine> list = await this._hoReturnStockTransferLineRepository.GetAsync(stockTransferId, companyId);
            IEnumerable<HOReturnStockTransferLine> lines = _mapper.Map<IEnumerable<HOReturnStockTransferLine>>(list);
            return lines;
        }

        public async Task<IEnumerable<HOReturnStockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId)
        {
            return await this._hoReturnStockTransferLineRepository.GetLineDetailsAsync(stockTransferLineId);
        }
        public async Task<IEnumerable<HOReturnStockTransferLine>> LoadProducts(int consignmentStockTransferId)
        {
            return await this._hoReturnStockTransferLineRepository.LoadProducts(consignmentStockTransferId);
        }
        public async Task<IEnumerable<HOReturnPurchaseOrderLines>> LoadPOLines(int consignmentStockTransferId)
        {
            return await this._hoReturnStockTransferLineRepository.LoadPOLines(consignmentStockTransferId);
        }
        public async Task SaveAsync(IEnumerable<HOReturnStockTransferLine> stockTransferLines, int stockTransferId)
        {
            await this._hoReturnStockTransferLineRepository.SaveAsync(stockTransferLines, stockTransferId);
        }
    }
}

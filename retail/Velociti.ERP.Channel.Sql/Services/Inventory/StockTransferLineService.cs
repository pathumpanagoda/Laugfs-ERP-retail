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
  public  class StockTransferLineService : IStockTransferLineService
    {
        private readonly IStockTransferLineRepository _stockTransferLineRepository;
        private readonly IMapper _mapper;

        public StockTransferLineService(IStockTransferLineRepository stockTransferLineRepository,IMapper mapper)
        {
            this._stockTransferLineRepository = stockTransferLineRepository;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<StockTransferLine>> GetAsync(int stockTransferId, int companyId)
        {
            IEnumerable<Model.StockTransferLine> list = await this._stockTransferLineRepository.GetAsync(stockTransferId, companyId);
            IEnumerable<StockTransferLine> lines = _mapper.Map<IEnumerable<StockTransferLine>>(list);
            return lines;
        }

        public async Task<IEnumerable<StockTransferDetail>> GetLineDetailsAsync(int stockTransferLineId)
        {
            return await this._stockTransferLineRepository.GetLineDetailsAsync(stockTransferLineId);
        }

        public async Task<IEnumerable<StockTransferLine>> LoadProducts(int stockTransferId)
        {
            return await this._stockTransferLineRepository.LoadProducts(stockTransferId);
        }

        //public Task<IEnumerable<StockTransferLine>> GetAsync(int stockTransferId, int companyId)
        //{
        //    IEnumerable<Model.StockTransferLine> list = this._stockTransferLineRepository.GetAsync(stockTransferId, companyId);
        //    IEnumerable<StockTransferLine> lines = _mapper.Map<IEnumerable>
        //}

        public async Task SaveAsync(IEnumerable<StockTransferLine> stockTransferLines, int stockTransferId)
        {
            await this._stockTransferLineRepository.SaveAsync(stockTransferLines, stockTransferId); 
        }
    }
}

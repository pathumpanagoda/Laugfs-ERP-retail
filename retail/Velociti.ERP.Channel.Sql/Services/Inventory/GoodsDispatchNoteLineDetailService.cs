using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class GoodsDispatchNoteLineDetailService : IGoodsDispatchNoteLineDetailService
    {
        private readonly IMapper mapper;
        private readonly IGoodsDispatchNoteLineDetailRepository goodsDispatchNoteLineDetailRepository;

        public GoodsDispatchNoteLineDetailService(IMapper mapper, IGoodsDispatchNoteLineDetailRepository goodsDispatchNoteLineDetailRepository)
        {
            this.mapper = mapper;
            this.goodsDispatchNoteLineDetailRepository = goodsDispatchNoteLineDetailRepository;
        }
       
        public async Task<IEnumerable<GoodsDispatchNoteLineDetail>> GetByHeaderIdAsync(int goodsDispatchNoteLineId)
        {
              return mapper.Map<IEnumerable<GoodsDispatchNoteLineDetail>>(await goodsDispatchNoteLineDetailRepository.GetByHeaderIdAsync(goodsDispatchNoteLineId));
        }

        public Task RemoveAsync(int goodsDispatchNoteLineDetailId)
        {
            throw new NotImplementedException();
        }

        public async Task SaveAsync(IEnumerable<GoodsDispatchNoteLineDetail> goodsDispatchNoteLineDetails)
        {
            var goodsDispatchNoteLineId = goodsDispatchNoteLineDetails.FirstOrDefault().GoodsDispatchNoteLineId;
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var savedLineDetails = await goodsDispatchNoteLineDetailRepository.GetByHeaderIdAsync(goodsDispatchNoteLineId.Value);
            IEnumerable<int> currentLineIds = goodsDispatchNoteLineDetails.Where(lo => lo.GoodsDispatchNoteLineDetailId != default).Select(lo => lo.GoodsDispatchNoteLineDetailId);

            IEnumerable<Model.GoodsDispatchNoteLineDetail> linesToRemove = savedLineDetails.Where(ol => !currentLineIds.Contains(ol.GoodsDispatchNoteLineDetailId));
            var  linesToAdd = goodsDispatchNoteLineDetails.Where(ol => ol.GoodsDispatchNoteLineDetailId == default);
            IEnumerable<Model.GoodsDispatchNoteLineDetail> newLines = mapper.Map<IEnumerable<Model.GoodsDispatchNoteLineDetail>>(linesToAdd);
            
            if (linesToRemove.Count() != 0)
                await this.goodsDispatchNoteLineDetailRepository.RemoveRangeAsync(linesToRemove.Select(eol => eol.GoodsDispatchNoteLineDetailId));

            await this.goodsDispatchNoteLineDetailRepository.AddRangeAsync(newLines);
            transactionScope.Complete();
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteLineSummary>> GetDetailsByHeaderId(int goodsDispatchNoteId) 
        {
            return await this.goodsDispatchNoteLineDetailRepository.GetDetailsByHeaderId(goodsDispatchNoteId);
        }
    }
}

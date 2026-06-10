using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class GoodsDispatchNoteLineService : IGoodsDispatchNoteLineService
    {
        private readonly IGoodsDispatchNoteLineRepository _goodsDispatchNoteLineRepository;
        private readonly IMapper _mapper;

        public GoodsDispatchNoteLineService(IGoodsDispatchNoteLineRepository goodsDispatchNoteLineRepository
            , IMapper mapper)
        {
            _goodsDispatchNoteLineRepository = goodsDispatchNoteLineRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetByHeaderIdAsync(int goodsDispatchNoteId)
        {
            //return await _goodsDispatchNoteLineRepository.GetByHeader(goodsDispatchNoteId);

            return _mapper.Map<IEnumerable<GoodsDispatchNoteLine>>(await _goodsDispatchNoteLineRepository.GetByHeaderId(goodsDispatchNoteId));
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetByHeaderAsync(int goodsDispatchNoteId)
        {
            return await _goodsDispatchNoteLineRepository.GetByHeader(goodsDispatchNoteId);
        }

        public async Task SaveAsync(GoodsDispatchNoteLine goodsDispatchNoteLine)
        {
            Model.GoodsDispatchNoteLine goodsDispatchNoteLineModel = _mapper.Map<Model.GoodsDispatchNoteLine>(goodsDispatchNoteLine);

            if (goodsDispatchNoteLineModel.GoodsDispatchNoteLineId == default)
            {
                goodsDispatchNoteLineModel.CreationDate = DateTime.Now;
                goodsDispatchNoteLineModel.CreatedUserId = goodsDispatchNoteLine.ModifiedUserId;

                foreach (Model.GoodsDispatchNoteLineDetail goodsDispatchNoteLineDetail in goodsDispatchNoteLineModel.GoodsDispatchNoteLineDetails)
                {
                    goodsDispatchNoteLineDetail.CreationDate = DateTime.Now;
                    goodsDispatchNoteLineModel.CreatedUserId = goodsDispatchNoteLine.ModifiedUserId;
                }

                goodsDispatchNoteLineModel.Quantity = goodsDispatchNoteLineModel.GoodsDispatchNoteLineDetails.Sum(ld => ld.Quantity ?? 0);
            }

            goodsDispatchNoteLineModel.GrossValue = (decimal)goodsDispatchNoteLineModel.Price * (int)goodsDispatchNoteLine.Quantity;

            if (goodsDispatchNoteLineModel.DiscountPct > 0)
                goodsDispatchNoteLineModel.DiscountValue = Math.Round(goodsDispatchNoteLineModel.GrossValue.Value * goodsDispatchNoteLineModel.DiscountPct.Value / 100, 2);
            //else if (goodsDispatchNoteLineModel.DiscountValue > 0)

            if (goodsDispatchNoteLineModel.DiscountValue > goodsDispatchNoteLineModel.GrossValue)
                throw new Exception("Line Discount cannot be greater than gross value.");

            goodsDispatchNoteLineModel.NetValue = goodsDispatchNoteLineModel.GrossValue - (goodsDispatchNoteLineModel.DiscountValue ?? 0);

            await _goodsDispatchNoteLineRepository.SaveAsync(goodsDispatchNoteLineModel);
        }

        public async Task RemoveAsync(int goodsDispatchNoteLineId)
        {
            await _goodsDispatchNoteLineRepository.RemoveAsync(goodsDispatchNoteLineId);
        }
    }
}

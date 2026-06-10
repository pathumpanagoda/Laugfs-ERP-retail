using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class UnitOfMeasureService : IUnitOfMeasureService
    {
        private readonly IUnitOfMeasuresRepository _unitOfMeasuresRepository;
        private readonly IMapper _mapper;

        public UnitOfMeasureService(IUnitOfMeasuresRepository unitOfMeasuresRepository, IMapper mapper)
        {
            _unitOfMeasuresRepository = unitOfMeasuresRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<UnitOfMeasure>>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.UnitOfMeasure> items = await _unitOfMeasuresRepository.GetAllAsync(companyId);
            IEnumerable<UnitOfMeasure> dataItems = _mapper.Map<IEnumerable<UnitOfMeasure>>(items);

            return new Response<IEnumerable<UnitOfMeasure>>() { Data = dataItems };
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.UnitOfMeasure> items = await _unitOfMeasuresRepository.GetAActivellAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListByProductAsync(int productId)
        {
            IEnumerable<Model.UnitOfMeasure> items = await _unitOfMeasuresRepository.GetAActivellByProductAsync(productId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task SaveAsync(UnitOfMeasure unitOfMeasure)
        {
             await _unitOfMeasuresRepository.SaveAsync(_mapper.Map<Model.UnitOfMeasure>(unitOfMeasure));
        }

        public async Task ToggleActivationAsync(int unitOfMeasureId, int modifiedUserId)
        {
            await _unitOfMeasuresRepository.ToggleActivationAsync(unitOfMeasureId, modifiedUserId);
        }

        public async Task<UnitOfMeasure> FindByIdAsync(int unitOfMeasureId)
        {
            var item = await _unitOfMeasuresRepository.FindByIdAsync(unitOfMeasureId);

            return _mapper.Map<UnitOfMeasure>(item);
        }
    }
}

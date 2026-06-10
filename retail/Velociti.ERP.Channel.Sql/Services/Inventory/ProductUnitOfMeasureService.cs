using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ProductUnitOfMeasureService : IProductUnitOfMeasureService
    {
        private readonly IProductUnitOfMeasuresRepository _unitOfMeasureRepository;
        private readonly IMapper _mapper;

        public ProductUnitOfMeasureService(IProductUnitOfMeasuresRepository unitOfMeasureRepository,IMapper mapper)
        {
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ProductUnitOfMeasure>> GetAllByProduct(int productId)
        {
            IEnumerable<Model.ProductUnitOfMeasure> items = await _unitOfMeasureRepository.GetAllByProductAsync(productId);
            IEnumerable<ProductUnitOfMeasure> dataItems = _mapper.Map<IEnumerable<ProductUnitOfMeasure>>(items);

            return dataItems;
        }

        public async Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId, int baseUOMId)
        {
            Model.ProductUnitOfMeasure items = await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure(productId, baseUOMId);
            ProductUnitOfMeasure dataItem = _mapper.Map<ProductUnitOfMeasure>(items);

            return dataItem;
        }

        public async Task<ProductUnitOfMeasure> GetProductSecondaryUnitOfMeasure(int productId)
        {
            Model.ProductUnitOfMeasure items = await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure(productId);
            ProductUnitOfMeasure dataItem = _mapper.Map<ProductUnitOfMeasure>(items);

            return dataItem;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int productId)
        {
            return _mapper.Map<IEnumerable<ShortList>>(await _unitOfMeasureRepository.GetActiveAllByProductAsync(productId));
        }

        public async Task SaveAsync(ProductUnitOfMeasure unitOfMeasure)
        {
            await _unitOfMeasureRepository.SaveAsync(_mapper.Map<Model.ProductUnitOfMeasure>(unitOfMeasure));
        }

        public async Task ToggleActivationAsync(int productId, int unitOfMeasureId, int modifiedUserId)
        {
            await _unitOfMeasureRepository.ToggleActivationAsync(productId, unitOfMeasureId, modifiedUserId);
        }
    }
}

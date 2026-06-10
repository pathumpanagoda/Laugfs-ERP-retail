using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class MachineProductComponentService : IMachineProductComponentService
    {
        private readonly IMachineProductComponentRepository _machineProductComponentRepository;
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfMeasuresRepository _unitOfMeasuresRepository;  

        public MachineProductComponentService(IMachineProductComponentRepository machineProductComponentRepository
            , IProductRepository productRepository
            , IUnitOfMeasuresRepository unitOfMeasuresRepository
            , IMapper mapper)
        {
            _machineProductComponentRepository = machineProductComponentRepository;
            _mapper = mapper;
            _productRepository = productRepository;
            _unitOfMeasuresRepository = unitOfMeasuresRepository;
        }

        public async Task<IEnumerable<MachineProductComponent>> GetAsync(int machineId)
        {
            try
            {
                var items = await _machineProductComponentRepository.GetAsync(machineId);
                IEnumerable<MachineProductComponent> dataItems = _mapper.Map<IEnumerable<MachineProductComponent>>(items);
                foreach (var item in dataItems)
                {
                    item.ProductName = _mapper.Map<Product>(await _productRepository.FindByIdAsync(item.ProductId)).ProductDescription;
                    item.DefaultUnitOfMeasureName = _mapper.Map<UnitOfMeasure>(await _unitOfMeasuresRepository.FindByIdAsync(item.DefaultUnitOfMeasureId ?? 0)).UnitOfMeasure1;
                    item.ComponentName = _mapper.Map<Product>(await _productRepository.FindByIdAsync(item.ComponentId)).ProductDescription;
                }
                return dataItems;
            }
            catch (Exception ex)
            {
               throw ex;
            }
            
        }

        public async Task<IEnumerable<MachineProductComponent>> GetWithStockAsync(int machineId)
        {
            var items = await _machineProductComponentRepository.GetWithStockAsync(machineId);

            return items;
        }
    }
}

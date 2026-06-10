using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;
using System.Linq;
using Retail.ERP.Domain.Entities.Common;


namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class SupplierService : ISupplierService  
    {
        private readonly ISuppliersRepository _supplierRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IMapper _mapper;

        public SupplierService(ISuppliersRepository repository, IDocCodeConfigRepository docCodeConfigRepository, IMapper mapper)
        {
            _supplierRepository = repository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _mapper = mapper;
        }

        public async Task<Response<Supplier>> FindByIdAsync(int supplierId)  
        {
            Model.Supplier item = await _supplierRepository.FindByIdAsync(supplierId);

            Supplier dataItem = _mapper.Map<Supplier>(item);

            return new Response<Supplier>() { Data = dataItem, Status = 0 };
        }

        public async Task<Response<IEnumerable<Supplier>>> GetAllAsync(int companyId)
        {
            IEnumerable<Domain.Entities.Procurement.Supplier> items = await _supplierRepository.GetAllAsync(companyId);
            IEnumerable<Supplier> dataItems = _mapper.Map<IEnumerable<Supplier>>(items);

            return new Response<IEnumerable<Supplier>>() { Data = dataItems, Status = 0 };
        }

        public async Task<IEnumerable<Supplier>> GeByProductsAsync(List<int> productIds, int companyId)
        {
            IEnumerable<Domain.Entities.Procurement.Supplier> items = await _supplierRepository.GetByProductsAsync(productIds, companyId);
            IEnumerable<Supplier> dataItems = _mapper.Map<IEnumerable<Supplier>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.Supplier> item = await _supplierRepository.GetActiveAllAsync(companyId);

            IEnumerable<ShortList> dataItem = _mapper.Map<IEnumerable<ShortList>>(item);

            return dataItem;
        }

        public async Task<Supplier> SaveAsync(Supplier supplier)
        {
            await _supplierRepository.SaveAsync(_mapper.Map<Model.Supplier>(supplier));

            return supplier;
        }

        public async Task ToggleActivationAsync(int supplierId, int modifiedUserId)
        {
            await _supplierRepository.ToggleActivationAsync(supplierId, modifiedUserId);
        }

        public async Task<IEnumerable<ShortList>> GetQualifiedShortListAsync(int companyId)
        {
            IEnumerable<Model.Supplier> items = await _supplierRepository.GetByCategoryAsync(companyId, (byte)Supplier.CategoryType.Qualified);

            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetSubContractorShortListAsync(int companyId)
        {
            IEnumerable<Model.Supplier> items = await _supplierRepository.GetByCategoryAsync(companyId, (byte)Supplier.CategoryType.SubContractors);

            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }
    }
}

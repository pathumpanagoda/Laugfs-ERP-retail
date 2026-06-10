using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class SupplierContactService : ISupplierContactService  
    {
        private readonly ISupplierContactRepository _supplierContactRepository;  
        private readonly IContactRepository _contactRepository;
        private readonly IMapper _mapper;

        public SupplierContactService(ISupplierContactRepository supplierContactRepository, IContactRepository contactRepository, IMapper mapper)
        {
            _supplierContactRepository = supplierContactRepository;
            _contactRepository = contactRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplierContact>> GetBySupplierIdAsync(int supplierId)  
        {
            IEnumerable<Model.SupplierContact> items = await _supplierContactRepository.GetBySupplierIdAsync(supplierId);  
            IEnumerable<SupplierContact> dataItems = _mapper.Map<IEnumerable<SupplierContact>>(items);

            return dataItems;
        }

        public async Task SaveAsync(SupplierContact supplierContact)  
        {
            bool isExists = await _supplierContactRepository.FindAsync(supplierContact.SupplierId, supplierContact.ContactId) != null;

            if (isExists)
                await _contactRepository.SaveAsync(_mapper.Map<Model.Contact>(supplierContact.Contact));
            else
                await _supplierContactRepository.SaveAsync(_mapper.Map<Model.SupplierContact>(supplierContact));
        }

        public async Task ToggleActivationAsync(int supplementaryManufacturerId, int contactId, int userId)
        {
            await _supplierContactRepository.ToggleActivationAsync(supplementaryManufacturerId, contactId, userId);
        }
    }
}

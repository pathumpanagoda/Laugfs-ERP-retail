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
    public class SupplementaryManufacturerContactService : ISupplementaryManufacturerContactService
    {
        private readonly ISupplementaryManufacturerContactRepository _supplementaryManufacturerContactRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IMapper _mapper;

        public SupplementaryManufacturerContactService(ISupplementaryManufacturerContactRepository supplementaryManufacturerContactRepository, IContactRepository contactRepository, IMapper mapper)
        {
            _supplementaryManufacturerContactRepository = supplementaryManufacturerContactRepository;
            _contactRepository = contactRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplementaryManufacturerContact>> GetBySupplementaryManufacturerIdAsync(int supplementaryManufacturerId)
        {
            IEnumerable<Model.SupplementaryManufacturerContact> items = await _supplementaryManufacturerContactRepository.GetBySupplementaryManufacturerIdAsync(supplementaryManufacturerId);
            IEnumerable<SupplementaryManufacturerContact> dataItems = _mapper.Map<IEnumerable<SupplementaryManufacturerContact>>(items);

            return dataItems;
        }

        public async Task SaveAsync(SupplementaryManufacturerContact supplementaryManufacturerContact)
        {
            bool isExists = await _supplementaryManufacturerContactRepository.FindAsync(supplementaryManufacturerContact.SupplementaryManufacturerId, supplementaryManufacturerContact.ContactId) != null;

            if (isExists)
                await _contactRepository.SaveAsync(_mapper.Map<Model.Contact>(supplementaryManufacturerContact.Contact));
            else
                await _supplementaryManufacturerContactRepository.SaveAsync(_mapper.Map<Model.SupplementaryManufacturerContact>(supplementaryManufacturerContact));
        }

        public async Task ToggleActivationAsync(int supplementaryManufacturerId, int contactId, int userId)
        {
            await _supplementaryManufacturerContactRepository.ToggleActivationAsync(supplementaryManufacturerId, contactId, userId);
        }
    }
}

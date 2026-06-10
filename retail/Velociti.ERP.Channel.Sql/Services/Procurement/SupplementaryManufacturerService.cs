using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class SupplementaryManufacturerService : ISupplementaryManufacturerService
    {
        private readonly ISupplementaryManufacturerRepository _supplementaryManufacturerRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;

        private readonly IMapper _mapper;

        public SupplementaryManufacturerService(ISupplementaryManufacturerRepository supplementaryManufacturerRepository, IDocCodeConfigRepository docCodeConfigRepository, IMapper mapper)
        {
            _supplementaryManufacturerRepository = supplementaryManufacturerRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplementaryManufacturer>> GetActiveAllAsync(int companyId)
        {
            IEnumerable<Model.SupplementaryManufacturer> items = await _supplementaryManufacturerRepository.GetActiveAllAsync(companyId);
            IEnumerable<SupplementaryManufacturer> dataItems = _mapper.Map<IEnumerable<SupplementaryManufacturer>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<SupplementaryManufacturer>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.SupplementaryManufacturer> items = await _supplementaryManufacturerRepository.GetAllAsync(companyId);
            IEnumerable<SupplementaryManufacturer> dataItems = _mapper.Map<IEnumerable<SupplementaryManufacturer>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShorListAsync(int companyId)
        {
            IEnumerable<Model.SupplementaryManufacturer> items = await _supplementaryManufacturerRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task SaveAsync(SupplementaryManufacturer supplementaryManufacturer)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (supplementaryManufacturer.SupplementaryManufacturerId == default)
                supplementaryManufacturer.SupplementaryManufacturerCode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.SupplementaryManufacture, supplementaryManufacturer.CompanyId.Value);

            await _supplementaryManufacturerRepository.SaveAsync(_mapper.Map<Model.SupplementaryManufacturer>(supplementaryManufacturer));

            transactionScope.Complete();
        }

        public async Task ToggleActivationAsync(int supplementaryManufacturerId, int modifiedUserId)
        {
            await _supplementaryManufacturerRepository.ToggleActivationAsync(supplementaryManufacturerId, modifiedUserId);
        }
    }
}

using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class BillOfMaterialService : IBillOfMaterialService
    {
        private readonly IBillOfMaterialsRepository _billOfMaterialsRepository;
        private readonly IMapper _mapper;

        public BillOfMaterialService(IBillOfMaterialsRepository billOfMaterialsRepository, IMapper mapper)
        {
            _billOfMaterialsRepository = billOfMaterialsRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.BillOfMaterial> items = await _billOfMaterialsRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int productId)
        {
            IEnumerable<Model.BillOfMaterial> items = await _billOfMaterialsRepository.GetActiveAllByProductAsync(companyId, productId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<BillOfMaterial>> GetAllActiveListForProductAsync(int companyId, int productId)
        {
            IEnumerable<Model.BillOfMaterial> items = await _billOfMaterialsRepository.GetActiveAllByProductAsync(companyId, productId);
            IEnumerable<BillOfMaterial> dataItems = _mapper.Map<IEnumerable<BillOfMaterial>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ShortList>> GetBillOfMaterialsShortListAsync(int companyId)  
        {
            IEnumerable<Model.BillOfMaterial> items = await _billOfMaterialsRepository.GetActiveBillOfMaterialsAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<BillOfMaterial> FindByIdAsync(int id)
        {
            var item = await _billOfMaterialsRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<BillOfMaterial>(item);

            return dataItem;
        }
        public async Task<IEnumerable<BillOfMaterial>> GetActiveAllAsync(int companyId)
        {
            var items = await _billOfMaterialsRepository.GetActiveAllAsync(companyId);
            var dataItems = _mapper.Map<IEnumerable<BillOfMaterial>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<BillOfMaterial>> GetAllAsync(int companyId, int userId)  
        {
            var items = await _billOfMaterialsRepository.GetAllAsync(companyId, userId);
            var dataItems = _mapper.Map<IEnumerable<BillOfMaterial>>(items);

            return dataItems;
        }
        public async Task SaveAsync(BillOfMaterial billOfMaterial)  
        {
            billOfMaterial.CreationDate = DateTime.Now;

            foreach (var line in billOfMaterial.BillOfMaterialLines)
            {
                line.CreationDate = DateTime.Now;
            }

            Model.BillOfMaterial dataItem = _mapper.Map<Model.BillOfMaterial>(billOfMaterial);

            await _billOfMaterialsRepository.SaveAsync(dataItem);
        }

        public async Task ToggleActivationAsync(int billOfMaterialId, int modifiedUserId, int companyId)
        {
            await _billOfMaterialsRepository.ToggleActivationAsync(billOfMaterialId, modifiedUserId, companyId);
        }
    }
}

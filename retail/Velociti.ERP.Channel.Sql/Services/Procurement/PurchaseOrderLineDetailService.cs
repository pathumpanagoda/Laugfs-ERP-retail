using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseOrderLineDetailService : IPurchaseOrderLineDetailService
    {
        private readonly IPurchaseOrderLineDetailsRepository _purchaseOrderLineDetailsRepository;    
        private readonly IMapper _mapper;


        public async Task<IEnumerable<PurchaseOrderLineDetail>> GetAsync(int purchaseOrderLineId)
        {
            var items = await _purchaseOrderLineDetailsRepository.GetAsync(purchaseOrderLineId);

            IEnumerable<PurchaseOrderLineDetail> dataItems = _mapper.Map<IEnumerable<PurchaseOrderLineDetail>>(items);

            return dataItems;
        }

        public async Task<PurchaseOrderLineDetail> AddPurchaseOrderLineDetailAsync(PurchaseOrderLineDetail purchaseOrderLineDetail)
        {

            return purchaseOrderLineDetail;
        }

        public async Task<IEnumerable<PurchaseOrderLineDetail>> GetSubmittedLineDetailsAsync(int companyId)
        {
            var items = await _purchaseOrderLineDetailsRepository.GetSubmittedLineDetailsAsync(companyId);
            IEnumerable<PurchaseOrderLineDetail> dataItems = _mapper.Map<IEnumerable<PurchaseOrderLineDetail>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<PurchaseOrderLineDetail>> GetSelectedLineDetailsAsync(List<int> salesOrderLineIds, int companyId)
        {
            var items = await _purchaseOrderLineDetailsRepository.GetSelectedLineDetailsAsync(salesOrderLineIds);

            IEnumerable<PurchaseOrderLineDetail> dataItems = _mapper.Map<IEnumerable<PurchaseOrderLineDetail>>(items);

            return dataItems;
        }

        public async Task SaveAsync(PurchaseOrderLineDetail purchaseOrderLineDetail)
        {
            await _purchaseOrderLineDetailsRepository.SaveAsync(_mapper.Map<Model.PurchaseOrderLineDetail>(purchaseOrderLineDetail));
        }

        public async Task DeleteAsync(int id)
        {
            await _purchaseOrderLineDetailsRepository.DeleteAsync(id);
        }
    }
}

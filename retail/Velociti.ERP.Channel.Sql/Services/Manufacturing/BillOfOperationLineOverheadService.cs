using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class BillOfOperationLineOverheadService : IBillOfOperationLineOverheadService
    {
        private readonly IBillOfOperationLineOverheadsRepository _billOfOperationLineOverheadRepository;      
        private readonly ISupportDataRepository _supportDataRepository;  
        private readonly IMapper _mapper;

        public BillOfOperationLineOverheadService(IBillOfOperationLineOverheadsRepository billOfOperationLineOverheadRepository, ISupportDataRepository supportDataRepository, IMapper mapper)  
        {
            _billOfOperationLineOverheadRepository = billOfOperationLineOverheadRepository;
            _supportDataRepository = supportDataRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BillOfOperationLineOverhead>> GetByBillOfOperationLineIdAsync(int billOfOperationLineId)        
        {
            IEnumerable<Model.BillOfOperationLineOverhead> items = await _billOfOperationLineOverheadRepository.GetByBillOfOperationLineIdAsync(billOfOperationLineId);    
            IEnumerable<BillOfOperationLineOverhead> dataItems = _mapper.Map<IEnumerable<BillOfOperationLineOverhead>>(items);

            return dataItems;
        }

        public async Task SaveAsync(BillOfOperationLineOverhead billOfOperationLineOverhead)    
        {
            await _billOfOperationLineOverheadRepository.SaveAsync(_mapper.Map<Model.BillOfOperationLineOverhead>(billOfOperationLineOverhead));
        }

        public async Task ToggleActivationAsync(int billOfOperationLineId, int overheadId, int userId)
        {
            await _billOfOperationLineOverheadRepository.ToggleActivationAsync(billOfOperationLineId, overheadId, userId);
        }
    }
}

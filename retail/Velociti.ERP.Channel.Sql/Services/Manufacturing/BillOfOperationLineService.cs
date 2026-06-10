using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing  
{
    public class BillOfOperationLineService : IBillOfOperationLineService
    {
        private readonly IBillOfOperationLinesRepository _billOfOperationLinesRepository;
        private readonly IMachinesRepository _machinesRepository;
        private readonly IBillOfOperationLineDetailService _billOfOperationLineDetailService;
        private readonly IMapper _mapper;

        public BillOfOperationLineService(IBillOfOperationLinesRepository billOfOperationLinesRepository 
            , IMachinesRepository machinesRepository  
            , IBillOfOperationLineDetailService billOfOperationLineDetailService
            , IMapper mapper)
        {
            _billOfOperationLinesRepository = billOfOperationLinesRepository;
            _machinesRepository = machinesRepository;
            _billOfOperationLineDetailService = billOfOperationLineDetailService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BillOfOperationLine>> GetAsync(int billOfOperationId)
        {
            var items = await _billOfOperationLinesRepository.GetAsync(billOfOperationId);

            foreach(var item in items)
            {
                item.BillOfOperationLineDetails = await _billOfOperationLineDetailService.GetAsync(item.BillOfOperationLineId);
            }

            return items;  
        }

        public async Task<BillOfOperationLine> AddBillOfOperationLineAsync(BillOfOperationLine billOfOperationLine)  
        {
            var machine = await _machinesRepository.FindByIdAsync(billOfOperationLine.MachineId.Value);
            billOfOperationLine.MachineCode = machine.MachineCode;
            billOfOperationLine.MachineName = machine.MachineName;
            billOfOperationLine.StandardRate = machine.StandardRate;
            billOfOperationLine.LabourRate = machine.LabourRate;

            return billOfOperationLine;
        }

        public async Task DeleteSecondaryMachineAsync(int id)
        {
            await _billOfOperationLinesRepository.DeleteSecondaryMachineAsync(id);
        }
    }
}

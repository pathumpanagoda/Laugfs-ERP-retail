using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing  
{
    public class MachineVisualPlanLineService : IMachineVisualPlanLineService
    {
        private readonly IMachineVisualPlanLinesRepository _machineVisualPlanLinesRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IMapper _mapper;

        public MachineVisualPlanLineService(IMachineVisualPlanLinesRepository machineVisualPlanLinesRepository
                                        , IWarehouseProductsRepository warehouseProductRepository
                                        , IMapper mapper)
        {
            _machineVisualPlanLinesRepository = machineVisualPlanLinesRepository;
            _warehouseProductsRepository = warehouseProductRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MachineVisualPlanLine>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            var items = await _machineVisualPlanLinesRepository.GetActiveAllAsync(startDate, endDate, companyId);

            TimeSpan morningShiftStart = TimeSpan.Parse("07:00"); // 7.00 AM
            TimeSpan morningShiftEnd = TimeSpan.Parse("19:00"); // 7.00 PM

            return items;
        }

        public async Task SaveAsync(MachineVisualPlanLine machineVisualPlanLine)
        {
            for (int i = 1; i <= machineVisualPlanLine.Quantity; i++)
            {
                DateTime startDate = machineVisualPlanLine.StartDate.Value;
                DateTime endDate = machineVisualPlanLine.StartDate.Value.AddHours(1);

                if (i > 1)
                {
                    startDate = machineVisualPlanLine.StartDate.Value.AddHours(i - 1);
                    endDate = startDate.AddHours(1);
                }
                var singleLine = new MachineVisualPlanLine
                {
                    RefDocLineId = machineVisualPlanLine.RefDocLineId,
                    StartDateTime = startDate,
                    EndDateTime = endDate,
                    MachineId = machineVisualPlanLine.MachineId
                };

                var modelLine = _mapper.Map<Model.MachineVisualPlanLine>(singleLine);
                await _machineVisualPlanLinesRepository.SaveAsync(modelLine);
            }
        }

        public async Task<IEnumerable<MachineVisualPlanLine>> GetByOrderLineIdAsync(int salesOrderLineId)
        {
            return _mapper.Map<IEnumerable<MachineVisualPlanLine>>(await _machineVisualPlanLinesRepository.GetByOrderLineIdAsync(salesOrderLineId));
        }

        public async Task ProcessMachineAvailabilityAsync(DateTime date, int userId)
        {
            await _machineVisualPlanLinesRepository.ProcessMachineAvailabilityAsync(date, userId);
        }

        public async Task ChangeToSecondaryMachineAsync(MachineVisualPlanLine productionPlanLine)
        {
            var model = _mapper.Map<Model.MachineVisualPlanLine>(productionPlanLine);
            model.StartDateTime = productionPlanLine.StartDate;

            await _machineVisualPlanLinesRepository.ChangeToSecondaryMachineAsync(model);
        }
    }
}

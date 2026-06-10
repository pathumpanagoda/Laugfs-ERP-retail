using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class ProductionOrderLineDetailService : IProductionOrderLineDetailService
    {
        private readonly IProductionOrderLineDetailsRepository _productionOrderLineDetailsRepository;
        private readonly IBillOfOperationLineDetailsRepository _billOfOperationLineDetailsRepository;
        private readonly IProductionOrderLinesRepository _productionOrderLinesRepository;
        private readonly IMapper _mapper;

        public ProductionOrderLineDetailService(IProductionOrderLineDetailsRepository productionOrderLineDetailsRepository
                                                , IBillOfOperationLineDetailsRepository billOfOperationLineDetailsRepository
                                                , IProductionOrderLinesRepository productionOrderLinesRepository
                                                , IMapper mapper)
        {
            _productionOrderLineDetailsRepository = productionOrderLineDetailsRepository;
            _billOfOperationLineDetailsRepository = billOfOperationLineDetailsRepository;
            _productionOrderLinesRepository = productionOrderLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductionOrderLineDetail>> GetProductLinesAsync(int productionOrderLineId)
        {
            var items = await _productionOrderLineDetailsRepository.GetProductLinesAsync(productionOrderLineId);
            var dataItems = _mapper.Map<IEnumerable<ProductionOrderLineDetail>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<MachineOverhead>> GetMachineOverheadsAsync(int productionOrderLineId)
        {
            var machineOverheads = new List<MachineOverhead>();

            Model.ProductionOrderLine productionOrderLine = await _productionOrderLinesRepository.GetByIdAsync(productionOrderLineId);

            Model.ProductionOrder productionOrder = productionOrderLine.ProductionOrder;
            Model.BillOfOperation billOfOperation = productionOrder.BillOfOperation;
            Model.Machine machine = productionOrderLine.Machine;

            foreach (Model.MachineLine machineLine in machine.MachineLines)
            {
                Model.SupportData overHeadInfo = machineLine.OverheadInformation;
                Model.BillOfOperationLine billOfOperationLine = billOfOperation?.BillOfOperationLines?.FirstOrDefault(l => l.MachineId == machineLine.MachineId);

                var machineOverhead = new MachineOverhead()
                {
                    OverheadName = overHeadInfo.SupportDataDescription,
                    ProductionOrderLineId = productionOrderLine.ProductionOrderLineId
                };

                machineOverhead.EstimatedOverheadCost = (machineLine.Amount ?? 0) / 60 * (billOfOperationLine?.StandardDuration ?? 0);

                if (productionOrder.BarcodeScannedStartDateTime.HasValue && productionOrderLine.ActualStartDateTime.HasValue && productionOrderLine.ActualEndDateTime.HasValue)
                    machineOverhead.ActualOverheadCost = (machineLine.Amount ?? 0) / 60 * (decimal)(productionOrderLine.ActualEndDateTime.Value - productionOrderLine.ActualStartDateTime.Value).TotalMinutes;

                if (productionOrder.BarcodeScannedStartDateTime.HasValue && !productionOrderLine.ActualStartDateTime.HasValue && productionOrderLine.ActualEndDateTime.HasValue)
                    machineOverhead.ActualOverheadCost = (machineLine.Amount ?? 0) / 60 * (decimal)(productionOrderLine.ActualEndDateTime.Value - productionOrder.BarcodeScannedStartDateTime.Value).TotalMinutes;

                machineOverheads.Add(machineOverhead);
            }

            return machineOverheads;
        }

        public async Task<IEnumerable<MachineOverhead>> GetMachineOverheadsForSemiFinishedAsync(int productionOrderLineId)
        {
            var items = await _productionOrderLineDetailsRepository.GetOverheadLinesAsync(productionOrderLineId);
            var dataItems = _mapper.Map<IEnumerable<MachineOverhead>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<AllocatedEmployee>> GetAllocatedEmployeesAsync(int productionOrderLineId)
        {
            var estimatedAllocatedEmployees = new List<AllocatedEmployee>();
            var actualAllocatedEmployees = new List<AllocatedEmployee>();

            TimeSpan morningShiftStart = TimeSpan.Parse("07:00"); // 7.00 AM
            TimeSpan morningShiftEnd = TimeSpan.Parse("19:00"); // 7.00 PM

            Model.ProductionOrderLine productionOrderLine = await _productionOrderLinesRepository.GetByIdAsync(productionOrderLineId);
            

            return estimatedAllocatedEmployees.Union(actualAllocatedEmployees).GroupBy(p => p.WorkstationCadreId).Select(p => p.First());
        }

        public async Task<IEnumerable<ProductionOrderLineDetail>> GetByProductionOrderAndMachineAsync(int productionOrderId, int machineId, byte productCategoryEnum)
        {
            var items = await _productionOrderLineDetailsRepository.GetByProductionOrderAndMachineAsync(productionOrderId, machineId, productCategoryEnum);
            var dataItems = _mapper.Map<IEnumerable<ProductionOrderLineDetail>>(items);

            return dataItems;
        }

        public async Task UpdateBarcodeAndQtyAsync(List<ProductionOrderLineDetail> productionOrderLineDetails)
        {
            var dataItems = _mapper.Map<List<Model.ProductionOrderLineDetail>>(productionOrderLineDetails);

            await _productionOrderLineDetailsRepository.UpdateBarcodeAndQtyAsync(dataItems);
        }
    }
}

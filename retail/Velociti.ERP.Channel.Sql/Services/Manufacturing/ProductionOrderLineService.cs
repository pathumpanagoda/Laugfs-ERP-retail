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
    public class ProductionOrderLineService : IProductionOrderLineService
    {
        private readonly IProductionOrderLinesRepository _productionOrderLinesRepository;
        private readonly IProductionOrdersRepository _productionOrdersRepository;
        private readonly IMapper _mapper;

        public ProductionOrderLineService(IProductionOrderLinesRepository productionOrderLinesRepository
                                         , IProductionOrdersRepository productionOrdersRepository
                                         , IMapper mapper)
        {
            _productionOrderLinesRepository = productionOrderLinesRepository;
            _productionOrdersRepository = productionOrdersRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductionOrderLine>> GetAsync(int productionOrderId)
        {
            var items = await _productionOrderLinesRepository.GetAsync(productionOrderId);
            var dataItems = new List<ProductionOrderLine>();

            foreach (Model.ProductionOrderLine item in items)
            {
                var dataItem = _mapper.Map<ProductionOrderLine>(item);
                Model.ProductionOrder productionOrder = item.ProductionOrder;
                var machineOverheads = await _productionOrderLinesRepository.GetMachineOverheadsAsync(item);
                var allocatedEmployees = await _productionOrderLinesRepository.GetAllocatedEmployeesAsync(item);

                Model.BillOfOperationLine billOfOperationLine = productionOrder.BillOfOperation?.BillOfOperationLines?.FirstOrDefault(l => l.MachineId == item.MachineId);

                if (billOfOperationLine != null)
                {
                    dataItem.GeneralLabourCost = ((item.Machine?.LabourRate ?? 0) / 60) * ((billOfOperationLine.StandardDuration ?? 0) + (billOfOperationLine.HandlingTime ?? 0));
                    dataItem.LabourCost = ((item.Machine?.LabourRate ?? 0) / 60) * ((billOfOperationLine.StandardDuration ?? 0) + (billOfOperationLine.HandlingTime ?? 0))
                                                    * allocatedEmployees.Where(e => !string.IsNullOrEmpty(e.EstimatedEmployee)).Count();
                }

                if (item.ActualStartDateTime.HasValue && dataItem.ActualEndDateTime.HasValue)
                {
                    dataItem.ActualMachineCost = ((item.Machine?.StandardRate ?? 0) / 60) * (decimal)(dataItem.ActualEndDateTime.Value - dataItem.ActualStartDateTime.Value).TotalMinutes;

                    dataItem.ActualLabourCost = ((item.Machine?.LabourRate ?? 0) / 60) * ((decimal)(dataItem.ActualEndDateTime.Value - dataItem.ActualStartDateTime.Value).TotalMinutes)
                                                  * allocatedEmployees.Where(e => !string.IsNullOrEmpty(e.ActualEmployee)).Count();

                }

                if (dataItem.BarcodeScannedStartDateTime.HasValue && !dataItem.ActualStartDateTime.HasValue && dataItem.ActualEndDateTime.HasValue)
                {
                    dataItem.ActualMachineCost = ((item.Machine?.StandardRate ?? 0) / 60) * (decimal)(dataItem.ActualEndDateTime.Value - dataItem.BarcodeScannedStartDateTime.Value).TotalMinutes;

                    dataItem.ActualLabourCost = ((item.Machine?.LabourRate ?? 0) / 60) * ((decimal)(dataItem.ActualEndDateTime.Value - dataItem.BarcodeScannedStartDateTime.Value).TotalMinutes)
                                                  * allocatedEmployees.Where(e => !string.IsNullOrEmpty(e.ActualEmployee)).Count();
                }

                dataItem.ActualOverheadCost = machineOverheads.Sum(p => p.ActualOverheadCost);
                dataItem.OverheadCost = machineOverheads.Sum(p => p.EstimatedOverheadCost);
                //dataItem.BarcodeScannedStartDateTime = productionOrder.BarcodeScannedStartDateTime;

                dataItems.Add(dataItem);
            }

            return dataItems;
        }

        public async Task<IEnumerable<ProductionOrderLine>> GetForSemiFinishedAsync(int productionOrderId)
        {
            var items = await _productionOrderLinesRepository.GetAsync(productionOrderId);
            var dataItems = _mapper.Map<IEnumerable<ProductionOrderLine>>(items);

            return dataItems;
        }

        public async Task UpdateActualStartDateAsync(int productionOrderId, int machineId)
        {
            await _productionOrderLinesRepository.UpdateActualStartDateAsync(productionOrderId, machineId);
        }

        public async Task UpdateActualStartDateWithWarehouseAsync(int productionOrderId, int machineId, string barcode)
        {
            await _productionOrderLinesRepository.UpdateActualStartDateWithWarehouseAsync(productionOrderId, machineId, barcode);
        }

        public async Task UpdateActualEndDateAsync(ProductionOrderLine productionOrderLine)
        {
            var model = _mapper.Map<Model.ProductionOrderLine>(productionOrderLine);
            await _productionOrderLinesRepository.UpdateActualEndDateAsync(model, productionOrderLine.Barcode);
        }

        public async Task UpdateActualEndDateTS01Async(ProductionOrderLine productionOrderLine)
        {
            var model = _mapper.Map<Model.ProductionOrderLine>(productionOrderLine);
            await _productionOrderLinesRepository.UpdateActualEndDateTS01Async(model, productionOrderLine.Barcode);
        }

        public async Task UpdateActualEndDateAsync(int productionOrderId)
        {
            var productionOrder = await _productionOrdersRepository.FindByIdAsync(productionOrderId);

            Model.ProductionPlanLine productionPlanLine = new Model.ProductionPlanLine { ProductionPlanLineId = productionOrder.RefDocId.Value };
        }
    }
}

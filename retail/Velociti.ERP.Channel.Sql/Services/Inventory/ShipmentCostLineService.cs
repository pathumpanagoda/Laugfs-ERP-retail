using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ShipmentCostLineService : IShipmentCostLineService
    {
        private readonly IMapper _mapper;
        private readonly IShipmentCostRepository _shipmentCostRepository;
        private readonly IShipmentCostLineRepository _shipmentCostLineRepository;

        public ShipmentCostLineService(IMapper mapper, IShipmentCostRepository shipmentCostRepository, IShipmentCostLineRepository shipmentCostLineRepository)
        {
            _mapper = mapper;
            _shipmentCostRepository = shipmentCostRepository;
            _shipmentCostLineRepository = shipmentCostLineRepository;
        }

        public async Task<IEnumerable<ShipmentCostLine>> GetByHeaderAsync(int shipmentCostId)
        {
            return _mapper.Map<IEnumerable<ShipmentCostLine>>(await _shipmentCostLineRepository.GetByHeaderIdAsync(shipmentCostId));
        }

        public async Task<ShipmentCost> SaveAsync(ShipmentCostLine shipmentCostLine)
        {
            shipmentCostLine.ChargeValueInBaseCurrency = shipmentCostLine.ChargeValue.Value * shipmentCostLine.ExchangeRate.Value;

            await _shipmentCostLineRepository.SaveAsync(_mapper.Map<Model.ShipmentCostLine>(shipmentCostLine));

            ShipmentCost shipmentCost = await UpdateHeaderAsync(shipmentCostLine.ShipmentCostId.Value, shipmentCostLine.ModifiedUserId);

            return shipmentCost;
        }

        public async Task<ShipmentCost> RemoveAsync(ShipmentCostLine shipmentCostLine)
        {
            await _shipmentCostLineRepository.RemoveAsync(_mapper.Map<Model.ShipmentCostLine>(shipmentCostLine));

            ShipmentCost shipmentCost = await UpdateHeaderAsync(shipmentCostLine.ShipmentCostId.Value, shipmentCostLine.ModifiedUserId);

            return shipmentCost;
        }

        #region private methods
        private async Task<ShipmentCost> UpdateHeaderAsync(int shipmentCostId, int? modifiedUserId)
        {
            IEnumerable<Model.ShipmentCostLine> shipmentCostLines = await _shipmentCostLineRepository.GetByHeaderIdAsync(shipmentCostId);

            var shipmentCost = new Model.ShipmentCost()
            {
                ShipmentCostId = shipmentCostId,
                TotalAllocatedCharges = shipmentCostLines.Where(li => li.IsAllocated ?? false).Sum(li => li.ChargeValueInBaseCurrency ?? 0),
                TotalUnAllocatedCharges = shipmentCostLines.Where(li => !li.IsAllocated ?? false).Sum(li => li.ChargeValueInBaseCurrency ?? 0),
                ModifiedUserId = modifiedUserId
            };

            await _shipmentCostRepository.UpdateHeaderAsync(shipmentCost);

            return _mapper.Map<ShipmentCost>(shipmentCost);
        }
        #endregion
    }
}

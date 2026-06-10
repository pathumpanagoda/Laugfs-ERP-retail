using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ShipmentQualityControlReturnLineService : IShipmentQualityControlReturnLineService
    {
        private readonly IShipmentQualityControlReturnLinesRepository _shipmentQualityControlReturnLinesRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IMapper _mapper;

        public ShipmentQualityControlReturnLineService(IShipmentQualityControlReturnLinesRepository shipmentQualityControlReturnLinesRepository
            , IWarehouseProductService warehouseProductService
            , IMapper mapper)
        {
            _shipmentQualityControlReturnLinesRepository = shipmentQualityControlReturnLinesRepository;
            _warehouseProductService = warehouseProductService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShipmentQualityControlReturnLine>> GetAsync(int shipmentQCReturnId, int companyId)
        {
            var items = await _shipmentQualityControlReturnLinesRepository.GetAsync(shipmentQCReturnId);

            var dataItems = _mapper.Map<IEnumerable<ShipmentQualityControlReturnLine>>(items);
            foreach (var row in dataItems)
            {
                var productQty = await _warehouseProductService.GetProductQuantity(default, row.ProductId.Value);

                row.AllocatedQuantity = productQty.AllocatedQuantity;
                row.OnHandQuantity = Convert.ToInt32(productQty.OnHandQuantity);
            }

            return dataItems;
        }

        public async Task SaveAsync(ShipmentQualityControlReturnLine shipmentQualityControlReturnLine)
        {
            if (shipmentQualityControlReturnLine.Quantity < shipmentQualityControlReturnLine.RejectedQuantity)
                throw new Exception("Invalid rejected quantity.");
            if (shipmentQualityControlReturnLine.RejectReasonId.HasValue && shipmentQualityControlReturnLine.RejectedQuantity == 0)
                throw new Exception("Invalid rejected quantity.");

            await _shipmentQualityControlReturnLinesRepository.SaveAsync(_mapper.Map<Model.ShipmentQualityControlReturnLine>(shipmentQualityControlReturnLine));
        }

        public async Task SaveListAsync(List<ShipmentQualityControlReturnLine> shipmentQualityControlReturnLines)
        {
            foreach(var line in shipmentQualityControlReturnLines)
            {
                if (line.Quantity < line.RejectedQuantity)
                    throw new Exception("Invalid rejected quantity.");
                if (line.RejectReasonId.HasValue && line.RejectedQuantity == 0)
                    throw new Exception("Invalid rejected quantity.");
                if (!line.RejectReasonId.HasValue && line.RejectedQuantity > 0)
                    throw new Exception("Invalid rejected reason.");

                await _shipmentQualityControlReturnLinesRepository.SaveAsync(_mapper.Map<Model.ShipmentQualityControlReturnLine>(line));
            }
        }
    }
}

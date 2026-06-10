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
    public class ShipmentQualityControlLineService : IShipmentQualityControlLineService
    {
        private readonly IShipmentQualityControlLinesRepository _shipmentQualityControlLinesRepository;
        private readonly IWarehouseProductService _warehouseProductService;
        private readonly IMapper _mapper;

        public ShipmentQualityControlLineService(IShipmentQualityControlLinesRepository shipmentQualityControlLinesRepository
            , IWarehouseProductService warehouseProductService
            , IMapper mapper)
        {
            _shipmentQualityControlLinesRepository = shipmentQualityControlLinesRepository;
            _warehouseProductService = warehouseProductService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShipmentQualityControlLine>> GetAsync(int shipmentQCId, int companyId)
        {
            var items = await _shipmentQualityControlLinesRepository.GetAsync(shipmentQCId);

            var dataItems = _mapper.Map<IEnumerable<ShipmentQualityControlLine>>(items);
            foreach (var row in dataItems)
            {
                var productQty = await _warehouseProductService.GetProductQuantity(companyId, row.ProductId.Value);

                row.AllocatedQuantity = productQty.AllocatedQuantity;
                row.OnHandQuantity = productQty.OnHandQuantity;

                int serialNo = 0;
                Int32.TryParse(row.SerialNumber, out serialNo);
                row.SerialNo = serialNo;
            }
            dataItems = dataItems.OrderBy(p => p.SerialNo);

            return dataItems;
        }

        public async Task SaveAsync(ShipmentQualityControlLine shipmentQualityControlLine)
        {
            if (shipmentQualityControlLine.Quantity < shipmentQualityControlLine.RejectedQuantity)
                throw new Exception("Invalid rejected quantity.");
            if (shipmentQualityControlLine.RejectReasonId.HasValue && shipmentQualityControlLine.RejectedQuantity == 0)
                throw new Exception("Invalid rejected quantity.");

            await _shipmentQualityControlLinesRepository.SaveAsync(_mapper.Map<Model.ShipmentQualityControlLine>(shipmentQualityControlLine));
        }

        public async Task SaveListAsync(List<ShipmentQualityControlLine> shipmentQualityControlLines)
        {
            foreach(var line in shipmentQualityControlLines)
            {
                if (line.Quantity < line.RejectedQuantity)
                    throw new Exception("Invalid rejected quantity.");
                if (line.RejectReasonId.HasValue && line.RejectedQuantity == 0)
                    throw new Exception("Invalid rejected quantity.");
                if (!line.RejectReasonId.HasValue && line.RejectedQuantity > 0)
                    throw new Exception("Invalid rejected reason.");

                await _shipmentQualityControlLinesRepository.SaveAsync(_mapper.Map<Model.ShipmentQualityControlLine>(line));
            }
        }
    }
}

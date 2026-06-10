using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class WarehousePalletService : IWarehousePalletService
    {
        private readonly IWarehousePalletsRepository _warehousePalletsRepository;
        private readonly IMapper _mapper;

        public WarehousePalletService(IWarehousePalletsRepository warehousePalletsRepository, IMapper mapper)
        {
            _warehousePalletsRepository = warehousePalletsRepository;
            _mapper = mapper;
        }

        public async Task<WarehousePallet> GetByBarcodeAsync(string barcode, int companyId)
        {
            var item = await _warehousePalletsRepository.GetByBarcodeAsync(barcode, companyId);
            var dataItem = _mapper.Map<WarehousePallet>(item);

            return dataItem;
        }

        public async Task<List<WarehousePallet>> GenerateBarcodesAsync(int companyId, int qty, string location)
        {
            var items = await _warehousePalletsRepository.GenerateBarcodesAsync(companyId, qty, location);
            var dataItem = _mapper.Map<List<WarehousePallet>>(items);

            return dataItem;
        }

        public async Task GeneratePalletBarcodesAsync(int qty, int companyId, int userId)
        {
            await _warehousePalletsRepository.GeneratePalletBarcodesAsync(qty, companyId, userId);
        }
    }
}

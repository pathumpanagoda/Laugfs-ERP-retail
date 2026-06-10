using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{  
    public class SemiFinishedGoodsQCScanningService : ISemiFinishedGoodsQCScanningService
    {
        private readonly ISemiFinishedGoodsQCScanningsRepository _semiFinishedGoodsQCScanningsRepository;    
        private readonly IMapper _mapper;

        public SemiFinishedGoodsQCScanningService(ISemiFinishedGoodsQCScanningsRepository semiFinishedGoodsQCScanningsRepository, IMapper mapper)  
        {
            _semiFinishedGoodsQCScanningsRepository = semiFinishedGoodsQCScanningsRepository;
            _mapper = mapper;
        }

        public async Task<SemiFinishedGoodsQCScanning> FindByIdAsync(int id)
        {
            var item = await _semiFinishedGoodsQCScanningsRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<SemiFinishedGoodsQCScanning>(item);

            return dataItem;
        }

        public async Task<IEnumerable<SemiFinishedGoodsQCScanning>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate, int userId)
        {
            return await _semiFinishedGoodsQCScanningsRepository.GetAllAsync(companyId, startDate, endDate, userId);
        }

        public async Task<SemiFinishedGoodsQCScanning> FindByBarcodeAsync(int productId, string barcode)
        {
            var record = await _semiFinishedGoodsQCScanningsRepository.FindByBarcodeAsync(productId, barcode);
            var dataItem = _mapper.Map<SemiFinishedGoodsQCScanning>(record);

            return dataItem;
        }

        public async Task SaveAsync(SemiFinishedGoodsQCScanning semiFinishedGoodsQCScanning)
        {
            Model.SemiFinishedGoodsQcscanning dataItem = _mapper.Map<Model.SemiFinishedGoodsQcscanning>(semiFinishedGoodsQCScanning);

            await _semiFinishedGoodsQCScanningsRepository.SaveAsync(dataItem);
        }

        public async Task CancelAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId)  
        {
            await _semiFinishedGoodsQCScanningsRepository.CancelAsync(semiFinishedGoodsQCScanningId, modifiedUserId);
        }

        public async Task ValidateAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId)  
        {
            await _semiFinishedGoodsQCScanningsRepository.ValidateAsync(semiFinishedGoodsQCScanningId, modifiedUserId);
        }

        public async Task SubmitAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId, byte statusEnum, string reworkAction)
        {
            await _semiFinishedGoodsQCScanningsRepository.SubmitAsync(semiFinishedGoodsQCScanningId, modifiedUserId, statusEnum, reworkAction);
        }

    }
}

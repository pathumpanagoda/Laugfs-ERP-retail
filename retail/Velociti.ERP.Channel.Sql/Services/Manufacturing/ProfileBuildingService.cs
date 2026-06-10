using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;

namespace Retail.ERP.Channel.Sql.Services.Manufacturing
{
    public class ProfileBuildingService : IProfileBuildingService
    {
        private readonly IProfileBuildingRepository _profileBuildingRepository;
        private readonly IMapper _mapper;

        public ProfileBuildingService(IProfileBuildingRepository profileBuildingRepository, IMapper mapper)
        {
            _profileBuildingRepository = profileBuildingRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProfileBuilding>> GetAllAsync(int companyId, int machineId, DateTime startDate, DateTime endDate)
        {
            var records = await _profileBuildingRepository.GetAllAsync(companyId, machineId, startDate, endDate);

            return records;
        }

        public async Task StockValidationForProfileBuildingAsync(int profileBuildingId, int productionQty)
        {
            await _profileBuildingRepository.StockValidationForProfileBuildingAsync(profileBuildingId, productionQty);
        }

        public async Task UpdateEndDateAsync(int profileBuildingId, int productionQty)
        {
            await _profileBuildingRepository.UpdateEndDateAsync(profileBuildingId, productionQty);
        }

        public async Task<IEnumerable<ProfileBuildingLine>> GetForBarcodePrintAsync(int profileBuildingId, int count)
        {
            return await _profileBuildingRepository.GetForBarcodePrintAsync(profileBuildingId, count);
        }

        public async Task UpdateBarcodePrintedAsync(List<int> profileBuildingLineIds)
        {
            await _profileBuildingRepository.UpdateBarcodePrintedAsync(profileBuildingLineIds);
        }

        public async Task SaveSemifinishedGoodsSequenceAsync(List<ProfileBuildingWarehouseProduct> profileBuildingWarehouseProducts)
        {
            await _profileBuildingRepository.SaveSemifinishedGoodsSequenceAsync(_mapper.Map<List<Model.ProfileBuildingWarehouseProduct>>(profileBuildingWarehouseProducts));
        }
    }
}

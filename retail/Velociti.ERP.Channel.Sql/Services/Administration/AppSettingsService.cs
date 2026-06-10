using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class AppSettingsService : IAppSettingsService
    {
        private readonly IAppSettingsRepository _appSettingsRepository;
        private readonly IMapper _mapper;

        public AppSettingsService(IAppSettingsRepository repository, IMapper mapper)
        {
            _appSettingsRepository = repository;
            _mapper = mapper;
        }

        public async Task<bool> ValidateTouchScreenPINAsync(string pin, int companyId)
        {
            return await _appSettingsRepository.ValidateTouchScreenPINAsync(pin, companyId);
        }

        public async Task<AppSetting> GetAllAsync(int companyId)
        {
            var item = await _appSettingsRepository.GetAllAsync(companyId);

            return _mapper.Map<AppSetting>(item);
        }

        public async Task SaveAsync(AppSetting appSetting)
        {
            await _appSettingsRepository.SaveAsync(_mapper.Map<Model.AppSetting>(appSetting), appSetting.ModifiedUserId.Value);
        }
    }
}

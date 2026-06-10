using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class CurrencyService : ICurrencyService
    {
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IMapper _mapper;

        public CurrencyService(ICurrencyRepository repository, IMapper mapper)
        {
            _currencyRepository = repository;
            _mapper = mapper;
        }

        public async Task<Currency> FindByIdAsync(int currencyId)
        {
            var item = await _currencyRepository.FindByIdAsync(currencyId);
            var dataItem = _mapper.Map<Currency>(item);

            return dataItem;
        }
        public async Task<Currency> FindByCodeAsync(string currencyCode)
        {
            var item = await _currencyRepository.FindByCodeAsync(currencyCode);  
            var dataItem = _mapper.Map<Currency>(item);

            return dataItem;
        }

        public async Task<Response<IEnumerable<Currency>>> GetAllAsync()
        {
            IEnumerable<Model.Currency> items = await _currencyRepository.GetAllAsync();
            IEnumerable<Currency> dataItems = _mapper.Map<IEnumerable<Currency>>(items);

            return new Response<IEnumerable<Currency>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync()
        {
            IEnumerable<Model.Currency> items = await _currencyRepository.GetActiveAllAsync();
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(Currency currency)
        {
            bool isCodeExists = currency.CurrencyId == default && await _currencyRepository.FindByCodeAsync(currency.CurrencyCode) != null;

            if (isCodeExists)
                throw new Exception("Currency code already exists.");

            await _currencyRepository.SaveAsync(_mapper.Map<Model.Currency>(currency));
        }

        public async Task ToggleActivationAsync(int id)
        {
            await _currencyRepository.ToggleActivationAsync(id);
        }
    }
}

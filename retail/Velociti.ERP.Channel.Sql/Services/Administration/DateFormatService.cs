using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class DateFormatService : IDateFormatService
    {
        private readonly IDateFormatRepository _dateFormatRepository;
        private readonly IMapper _mapper;

        public DateFormatService(IDateFormatRepository repository, IMapper mapper)
        {
            _dateFormatRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListAsync()
        {
            IEnumerable<Model.DateFormat> items = await _dateFormatRepository.GetActiveAllAsync();
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }
    }
}

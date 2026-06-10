using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Administration;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class DocTypeConfigService : IDocTypeConfigService
    {
        private readonly IMapper _mapper;
        private readonly IDocTypeConfigRepository _docTypeConfigRepository;

        public DocTypeConfigService(IDocTypeConfigRepository docTypeConfigRepository, IMapper mapper)
        {
            _docTypeConfigRepository = docTypeConfigRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ShortList>>> GetModuleShortListAsync()
        {
            IEnumerable<Model.DocTypeConfig> items = await _docTypeConfigRepository.GetActiveAllAsync();

            IEnumerable<ShortList> dataItems = items.GroupBy(i => new { i.ModuleEnum, i.ModuleName })
                                                    .Select(gdtc => new ShortList
                                                    {
                                                        Id = gdtc.Key.ModuleEnum,
                                                        Description = gdtc.Key.ModuleName
                                                    });

            return new Response<IEnumerable<ShortList>>() { Data = dataItems };
        }
    }
}

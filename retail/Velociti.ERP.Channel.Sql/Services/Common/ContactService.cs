using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Common;

namespace Retail.ERP.Channel.Sql.Services.Common
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;
        private readonly IMapper _mapper;

        public ContactService(IContactRepository contactRepository, IMapper mapper)
        {
            _contactRepository = contactRepository;
            _mapper = mapper;
        }

        public async Task SaveAsync(Contact contact)
        {
            await _contactRepository.SaveAsync(_mapper.Map<Model.Contact>(contact));
        }
    }
}

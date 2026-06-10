using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Manufacturing;
using static Retail.ERP.Domain.Entities.Manufacturing.MouldProduct;

namespace Retail.ERP.Channel.Sql.Services.HR  
{
    public class MouldProductService : IMouldProductService
    {
        private readonly IMouldProductsRepository _mouldProductsRepository;  
        private readonly IMapper _mapper;

        public MouldProductService(IMouldProductsRepository repository  
            , IMapper mapper)
        {
            _mouldProductsRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<MouldProduct>>> GetAllAsync(int companyId, int mouldId)
        {
            IEnumerable<MouldProduct> dataItems = await _mouldProductsRepository.GetAllAsync(companyId, mouldId);

            return new Response<IEnumerable<MouldProduct>>() { Data = dataItems, Status = 0 };
        }

        public async Task ToggleActivationAsync(int mouldId, int productId, int loggedInUserId)
        {
            await _mouldProductsRepository.ToggleActivationAsync(mouldId, productId, loggedInUserId);
        }

    }
}

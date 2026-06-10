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
    public class TyreSpecificationsService : ITyreSpecificationsService
    {
        private readonly ITyreSpecificationsRepository _tyreSpecificationsRepository;
        private readonly IMapper _mapper;

        public TyreSpecificationsService(ITyreSpecificationsRepository tyreSpecificationsRepository, IMapper mapper)
        {
            this._tyreSpecificationsRepository = tyreSpecificationsRepository;
            this._mapper = mapper;
        }
        public Task<TyreSpecification> FindByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<TyreSpecification> FindByProductIdAsync(int productId)
        {
            Model.TyreSpecification data = await this._tyreSpecificationsRepository.FindByProductIdAsync(productId);
            TyreSpecification lines = _mapper.Map<TyreSpecification>(data);
            return lines;
        }

        public async Task<IEnumerable<TyreSpecification>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.TyreSpecification> data = await this._tyreSpecificationsRepository.GetAllAsync(companyId);
            IEnumerable<TyreSpecification> lines = _mapper.Map<IEnumerable<TyreSpecification>>(data);
            return lines;
           
        }

        public async Task SaveAsync(TyreSpecification tyreSpecification)
        {
            Model.TyreSpecification entity = _mapper.Map<Model.TyreSpecification>(tyreSpecification);
            await this._tyreSpecificationsRepository.SaveAsync(entity);
        }

        public async Task ToggleActivationAsync(int tyreSpecificationId, int modifiedUserId)
        {
            await this._tyreSpecificationsRepository.ToggleActivationAsync(tyreSpecificationId, modifiedUserId);
        }
    }
}

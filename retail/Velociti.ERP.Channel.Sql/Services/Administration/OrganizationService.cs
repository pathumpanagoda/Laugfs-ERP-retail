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
using static Retail.ERP.Domain.Entities.Administration.OrganizationUnit;

namespace Retail.ERP.Channel.Sql.Services.Administration
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IHoldingsRepository _holdingsRepository;
        private readonly ISubGroupsRepository _subGroupsRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IDepartmentsRepository _departmentsRepository;
        private readonly IDivisionsRepository _divisionsRepository;
        private readonly IMapper _mapper;

        public OrganizationService(IOrganizationRepository repository
            , IHoldingsRepository holdingsRepository
            , ISubGroupsRepository subGroupsRepository
            , ICompanyRepository companyRepository
            , IDepartmentsRepository departmentsRepository
            , IDivisionsRepository divisionsRepository
            , IMapper mapper)
        {
            _organizationRepository = repository;
            _holdingsRepository = holdingsRepository;
            _subGroupsRepository = subGroupsRepository;
            _companyRepository = companyRepository;
            _departmentsRepository = departmentsRepository;
            _divisionsRepository = divisionsRepository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<HierarchyTemplate>>> GetHierarchyAsync()
        {
            IEnumerable<Model.HierarchyTemplate> items = await _organizationRepository.GetHierarchyAsync();
            IEnumerable<HierarchyTemplate> dataItems = _mapper.Map<IEnumerable<HierarchyTemplate>>(items);

            return new Response<IEnumerable<HierarchyTemplate>>() { Data = dataItems, Status = 0 };
        }

        public async Task<Response<OrganizationUnit>> FindByIdAsync(string key)
        {
            string[] keys = key.Split('-'); // TypeEnum-Id

            TypeEnum typeEnum = (TypeEnum)Convert.ToByte(keys[0]);
            int id = Convert.ToInt32(keys[1]);

            OrganizationUnit organizationUnit = null;

            if(typeEnum == TypeEnum.Holding)
            {
                var record = await _holdingsRepository.FindByIdAsync(id);
                organizationUnit = _mapper.Map<OrganizationUnit>(record);
            }
            else if (typeEnum == TypeEnum.SubGroup)
            {
                var record = await _subGroupsRepository.FindByIdAsync(id);
                organizationUnit = _mapper.Map<OrganizationUnit>(record);
            }
            else if (typeEnum == TypeEnum.Company)
            {
                var record = await _companyRepository.FindByIdAsync(id);
                organizationUnit = _mapper.Map<OrganizationUnit>(record);
            }
            else if (typeEnum == TypeEnum.Department)
            {
                var record = await _departmentsRepository.FindByIdAsync(id);
                organizationUnit = _mapper.Map<OrganizationUnit>(record);
            }
            else if (typeEnum == TypeEnum.Division)
            {
                var record = await _divisionsRepository.FindByIdAsync(id);
                organizationUnit = _mapper.Map<OrganizationUnit>(record);
            }

            return new Response<OrganizationUnit>() { Data = organizationUnit, Status = 0 };
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListByTypeAsync(TypeEnum typeEnum)
        {
            IEnumerable<ShortList> dataItems = null;

            if (typeEnum == TypeEnum.Holding)
            {
                var items = await _holdingsRepository.GetActiveAllAsync();
                dataItems = _mapper.Map<IEnumerable<ShortList>>(items);
            }
            else if (typeEnum == TypeEnum.SubGroup)
            {
                var items = await _subGroupsRepository.GetActiveAllAsync();
                dataItems = _mapper.Map<IEnumerable<ShortList>>(items);
            }
            else if (typeEnum == TypeEnum.Company)
            {
                var items = await _companyRepository.GetAllAsync();
                dataItems = _mapper.Map<IEnumerable<ShortList>>(items);
            }
            else if (typeEnum == TypeEnum.Department)
            {
                var items = await _departmentsRepository.GetActiveAllAsync(0);
                dataItems = _mapper.Map<IEnumerable<ShortList>>(items);
            }
            else if (typeEnum == TypeEnum.Division)
            {
                var items = await _divisionsRepository.GetActiveAllAsync();
                dataItems = _mapper.Map<IEnumerable<ShortList>>(items);
            }

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task SaveAsync(OrganizationUnit organizationUnit)
        {
            if(organizationUnit.Type == (int)TypeEnum.Holding)
            {
                bool isCodeExists = organizationUnit.Id == default && await _holdingsRepository.FindByCodeAsync(organizationUnit.Code) != null;

                if (isCodeExists)
                    throw new Exception("Holding code already exists.");

                await _holdingsRepository.SaveAsync(_mapper.Map<Model.Holding>(organizationUnit));
            }
            else if(organizationUnit.Type == (int)TypeEnum.SubGroup)
            {
                bool isCodeExists = organizationUnit.Id == default && await _subGroupsRepository.FindByCodeAsync(organizationUnit.Code) != null;

                if (isCodeExists)
                    throw new Exception("Sub group code already exists.");

                await _subGroupsRepository.SaveAsync(_mapper.Map<Model.SubGroup>(organizationUnit));
            }
            else if (organizationUnit.Type == (int)TypeEnum.Company)
            {
                bool isCodeExists = organizationUnit.Id == default && await _companyRepository.FindByCodeAsync(organizationUnit.Code) != null;

                if (isCodeExists)
                    throw new Exception("Company code already exists.");

                await _companyRepository.SaveAsync(_mapper.Map<Model.Company>(organizationUnit));
            }
            else if (organizationUnit.Type == (int)TypeEnum.Department)
            {
                bool isCodeExists = organizationUnit.Id == default && await _departmentsRepository.FindByCodeAsync(organizationUnit.Code) != null;

                if (isCodeExists)
                    throw new Exception("Department code already exists.");

                Model.Company company = await _companyRepository.FindByIdAsync(organizationUnit.ParentId.Value);

                organizationUnit.CurrencyId = company.CurrencyId;

                await _departmentsRepository.SaveAsync(_mapper.Map<Model.Department>(organizationUnit));
            }
            else if (organizationUnit.Type == (int)TypeEnum.Division)
            {
                bool isCodeExists = organizationUnit.Id == default && await _divisionsRepository.FindByCodeAsync(organizationUnit.Code) != null;

                if (isCodeExists)
                    throw new Exception("Division code already exists.");

                Model.Department department = await _departmentsRepository.FindByIdAsync(organizationUnit.ParentId.Value);

                organizationUnit.CurrencyId = department.CurrencyId;

                await _divisionsRepository.SaveAsync(_mapper.Map<Model.Division>(organizationUnit));
            }
        }

        public async Task ToggleActivationAsync(HierarchyTemplate hierarchyTemplate)
        {
            string[] keys = hierarchyTemplate.Id.Split('-'); // TypeEnum-Id

            TypeEnum typeEnum = (TypeEnum)Convert.ToByte(keys[0]);
            int id = Convert.ToInt32(keys[1]);

            if (typeEnum == TypeEnum.Department)
                await _departmentsRepository.ToggleActivationAsync(id, hierarchyTemplate.ModifiedUserId);
            if (typeEnum == TypeEnum.Division)
                await _divisionsRepository.ToggleActivationAsync(id, hierarchyTemplate.ModifiedUserId);
        }
    }
}

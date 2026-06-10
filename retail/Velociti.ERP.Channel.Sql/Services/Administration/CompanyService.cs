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
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository repository, IMapper mapper)
        {
            _companyRepository = repository;
            _mapper = mapper;
        }

        public async Task<Response<IEnumerable<ShortList>>> GetShortListForAssignUserAsync(int userId)
        {
            IEnumerable<Model.Company> items = await _companyRepository.GetForAssignUserAsync(userId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return new Response<IEnumerable<ShortList>>() { Data = dataItems, Status = 0 };
        }

        public async Task<OrganizationUnit> GetByIdAsync(int companyId)
        {
            return _mapper.Map<OrganizationUnit>(await _companyRepository.FindByIdAsync(companyId));
        }

        public async Task<bool> UpdateFileNamesAsync(List<string> documents, int companyId)
        {
            return await _companyRepository.UpdateFileNamesAsync(documents, companyId);
        }

        public async Task<bool> DeleteFileNamesAsync(string fileName, int companyId)
        {
            return await _companyRepository.DeleteFileNamesAsync(fileName, companyId);
        }

        public async Task<Company> NewCompanyAsync(string companyName, string companyCode, int subGroup)
        {


            var newCompany = await _companyRepository.NewCompanyAsync(companyName, companyCode, subGroup);
            return _mapper.Map<Company>(newCompany);




        }
        // Implementation of the new GetAllAsync method
        public async Task<Response<IEnumerable<Company>>> GetAllAsync()
        {
            IEnumerable<Model.Company> companies = await _companyRepository.GetAllAsync();
            IEnumerable<Company> mappedCompanies = _mapper.Map<IEnumerable<Company>>(companies);
            return new Response<IEnumerable<Company>>()
            {
                Data = mappedCompanies,
                Status = 0
            };
        }
    }
}
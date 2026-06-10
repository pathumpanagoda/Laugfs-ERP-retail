using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface ICompanyRepository
    {
        Task<Company> FindByCodeAsync(string code);
        Task<Company> FindByIdAsync(int companyId);
        Task<IEnumerable<Company>> GetAllAsync();
        Task SaveAsync(Company company);
        Task<IEnumerable<Company>> GetForAssignUserAsync(int userId);
        Task<bool> UpdateFileNamesAsync(List<string> documents, int companyId);
        Task<bool> DeleteFileNamesAsync(string fileName, int companyId);
        Task<Company> NewCompanyAsync(string companyName, string companyCode, int subGroupId);
        
     
    }
}

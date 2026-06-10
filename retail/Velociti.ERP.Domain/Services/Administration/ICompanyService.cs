using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.ExtendedProperties;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface ICompanyService
    {
        Task<Response<IEnumerable<ShortList>>> GetShortListForAssignUserAsync(int userId);
        Task<OrganizationUnit> GetByIdAsync(int companyId);
        Task<bool> UpdateFileNamesAsync(List<string> documents, int companyId);
        Task<bool> DeleteFileNamesAsync(string fileName, int companyId);
        Task<Entities.Administration.Company> NewCompanyAsync(string companyName, string companyCode,int SubGroupId);
        Task<Response<IEnumerable<Entities.Administration.Company>>> GetAllAsync();
      
    }
}

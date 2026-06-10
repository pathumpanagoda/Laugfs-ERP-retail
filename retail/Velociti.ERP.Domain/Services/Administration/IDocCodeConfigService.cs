using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IDocCodeConfigService
    {
        Task<Response<IEnumerable<DocCodeConfig>>> GetAllAsync();
        Task SaveAsync(DocCodeConfig docCodeConfig);
        Task ToggleActivationAsync(int id, int modifiedUserId);
        Task<string> GetNextSequenceNumberAsync(Module.DocumentType documentType, int companyId);
    }
}

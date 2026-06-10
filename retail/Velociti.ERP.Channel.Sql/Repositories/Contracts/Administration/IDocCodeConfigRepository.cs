using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IDocCodeConfigRepository
    {
        Task<IEnumerable<DocCodeConfig>> GetAllAsync();
        Task<string> GetNextSequenceNumberAsync(MarangoniERPContext context, Domain.Entities.Administration.Module.DocumentType documentType, int companyId);
        Task<string> GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId);
        Task<string> GetNextSequenceNumberForProductAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId, int categoryId);
        Task<int> GetNextSequenceNumberValueAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId);
        Task SaveAsync(DocCodeConfig docCodeConfig);
        Task ToggleActivationAsync(int id, int modifiedUserId);
    }
}

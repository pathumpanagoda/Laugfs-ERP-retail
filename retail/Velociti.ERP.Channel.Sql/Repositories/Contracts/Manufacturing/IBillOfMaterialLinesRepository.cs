using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IBillOfMaterialLinesRepository  
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.BillOfMaterialLine>> GetAsync(int billOfMaterialId);
        Task<IEnumerable<Domain.Entities.Manufacturing.BillOfMaterialLine>> GetByBOOAsync(int billOfOperationId);    
        Task<BillOfMaterialLine> GetRawMaterialsByBOMAsync(int billOfMaterialId, int productId);
        Task<IEnumerable<BillOfMaterialLine>> GetLinesByBOMAsync(int billOfMaterialId);
    }
}

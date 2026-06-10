using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IBillOfMaterialLineService
    {
        Task<IEnumerable<BillOfMaterialLine>> GetAsync(int billOfMaterialLineId);
        Task<BillOfMaterialLine> GetRawMaterialsByBOMAsync(int billOfMaterialId, int productId);
        Task<BillOfMaterialLine> AddBillOfMaterialLineAsync(BillOfMaterialLine billOfMaterialLine);  
    }
}

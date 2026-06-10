using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IMaterialRequisitionNoteLineService
    {
        Task<IEnumerable<MaterialRequisitionNoteLine>> GetAsync(int mrnId, int companyId);
        Task<MaterialRequisitionNoteLine> AddMaterialRequisitionNoteLineAsync(MaterialRequisitionNoteLine materialRequisitionNoteLine);
    }
}

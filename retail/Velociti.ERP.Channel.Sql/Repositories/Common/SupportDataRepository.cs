using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class SupportDataRepository : ISupportDataRepository
    {
        private readonly MarangoniERPContext _context;

        public SupportDataRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupportData>> GetActiveAllByTypeAsync(Domain.Entities.Common.SupportData.TypeEnum typeEnum)
        {
            return await _context.SupportDatas.Where(p => p.TypeEnum == (int)typeEnum && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<SupportData>> GetActiveAllByTypeAsync(int companyId, Domain.Entities.Common.SupportData.TypeEnum typeEnum)
        {
            return await _context.SupportDatas.Where(p => p.CompanyId == companyId && p.TypeEnum == (int)typeEnum && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<SupportData>> GetAllByTypeAsync(int companyId, Domain.Entities.Common.SupportData.TypeEnum typeEnum)
        {
            return await _context.SupportDatas.Where(p => p.CompanyId == companyId && p.TypeEnum == (int)typeEnum).ToListAsync();
        }

        public async Task<SupportData> FindByCodeAsync(int companyId, Domain.Entities.Common.SupportData.TypeEnum typeEnum, string code)
        {
            return await _context.SupportDatas.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.TypeEnum == (int)typeEnum && c.SupportDataCode == code);
        }

        public async Task SaveAsync(Domain.Entities.Common.SupportData.TypeEnum typeEnum, SupportData supportData)
        {
            try
            {
                if (supportData.SupportDataId == default)
                {
                    supportData.CreationDate = DateTime.Now;
                    supportData.TypeEnum = (int)typeEnum;
                    await _context.SupportDatas.AddAsync(supportData);


                }
                else
                {
                    supportData.CreationDate = default;
                    supportData.TypeEnum = (int)typeEnum;
                    _context.SupportDatas.Attach(supportData);
                    _context.Entry(supportData).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public async Task ToggleActivationAsync(int id, int loggedInUserId)
        {
            SupportData supportData = await _context.SupportDatas.FirstAsync(c => c.SupportDataId == id);

            supportData.ExpiryDate = supportData.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            supportData.ModifiedUserId = loggedInUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SupportData>> GetActiveAllReasonsAsync(int companyId)
        {
            return await _context.SupportDatas.Where(c => c.CompanyId == companyId && c.TypeEnum >= (int)Domain.Entities.Common.SupportData.TypeEnum.PurchaseReturnReason && c.TypeEnum <= (int)Domain.Entities.Common.SupportData.TypeEnum.StockAdjustmentReason).ToListAsync();

        }

        public async Task<IEnumerable<SupportData>> GetActiveAllOverheadInformationsAsync(int companyId)
        {
            return await _context.SupportDatas.Where(c => c.CompanyId == companyId && c.TypeEnum == (int)Domain.Entities.Common.SupportData.TypeEnum.OverheadInformation).ToListAsync();

        }

        public async Task<SupportData> FindByIdAsync(int id)
        {
            return await _context.SupportDatas.FirstOrDefaultAsync(c => c.SupportDataId == id);

        }
    }
}

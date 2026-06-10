using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Administration  
{
    public class AgingBucketsRepository : IAgingBucketsRepository  
    {
        private readonly MarangoniERPContext _context;
        private readonly IAuditLogRepository _auditLogRepository;

        public AgingBucketsRepository(MarangoniERPContext context, IAuditLogRepository auditLogRepository)  
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
        }
        public async Task<AgingBucket> FindByIdAsync(int id)
        {
            return await _context.AgingBuckets.FirstOrDefaultAsync(c => c.AgingBucketId == id);

        }

        public async Task<IEnumerable<Domain.Entities.Administration.AgingBucket>> GetAllAsync(int companyId)  
        {
            var result = from a in _context.AgingBuckets
                         where a.CompanyId == companyId
                         select new Domain.Entities.Administration.AgingBucket
                         {
                             AgingBucketId = a.AgingBucketId,
                             CompanyId = a.CompanyId,
                             TypeEnum = a.TypeEnum,
                             TypeName = a.TypeEnum == (byte)Domain.Entities.Administration.AgingBucket.Type.Customer ? "Customer"
                                : a.TypeEnum == (byte)Domain.Entities.Administration.AgingBucket.Type.Supplier ? "Supplier" : "-",
                             StatusEnum = a.StatusEnum,
                             StatusName = a.StatusEnum == (byte)Domain.Entities.Administration.AgingBucket.Status.New ? "New"
                                : a.StatusEnum == (byte)Domain.Entities.Administration.AgingBucket.Status.Submitted ? "Submitted"
                                : a.StatusEnum == (byte)Domain.Entities.Administration.AgingBucket.Status.Cancelled ? "Cancelled" : "-",
                             Description = a.Description,
                             StartDays = a.StartDays,
                             EndDays = a.EndDays,
                             CreationDate = a.CreationDate,
                             ExpiryDate = a.ExpiryDate
                         };
            return await result.ToListAsync();
        }

        public async Task<AgingBucket> FindByCodeAsync(int companyId, string code)
        {
            return await _context.AgingBuckets.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Description == code);
        }

        public async Task SaveAsync(AgingBucket agingBucket)
        {
            try
            {
                if (agingBucket.AgingBucketId == default)
                {
                    agingBucket.CreationDate = DateTime.Now;
                    await _context.AgingBuckets.AddAsync(agingBucket);
                    await _context.SaveChangesAsync();

                    //await _auditLogRepository.SaveAsync("Aging Bucket"
                    //    , Domain.Entities.Common.AuditLog.CREATE
                    //    , agingBucket.CompanyId
                    //    , agingBucket.ModifiedUserId
                    //    , agingBucket.AgingBucketId.ToString());
                }
                else
                {
                    agingBucket.CreationDate = default;
                    _context.AgingBuckets.Attach(agingBucket);
                    _context.Entry(agingBucket).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                }

                
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public async Task SubmitAsync(int agingBucketId, int modifiedUserId)  
        {
            var record = await _context.AgingBuckets.FirstAsync(c => c.AgingBucketId == agingBucketId);

            record.StatusEnum = (byte)Domain.Entities.Administration.AgingBucket.Status.Submitted;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

        }

        public async Task ToggleActivationAsync(int id, int loggedInUserId)
        {
            AgingBucket agingBucket = await _context.AgingBuckets.FirstAsync(c => c.AgingBucketId == id);

            if (agingBucket.ExpiryDate == null)
            {
                agingBucket.ExpiryDate = DateTime.Now;
                agingBucket.StatusEnum = (byte)Domain.Entities.Administration.AgingBucket.Status.Cancelled;
            }
            else
            {
                agingBucket.ExpiryDate = (DateTime?)null;
                agingBucket.StatusEnum = (byte)Domain.Entities.Administration.AgingBucket.Status.New;
            }
            agingBucket.ModifiedUserId = loggedInUserId;

            await _context.SaveChangesAsync();
        }

    }
}

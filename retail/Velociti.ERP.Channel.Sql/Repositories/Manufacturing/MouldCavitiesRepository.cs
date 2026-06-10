using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MouldCavitiesRepository : IMouldCavitiesRepository
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public MouldCavitiesRepository(MarangoniERPContext context, IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<IEnumerable<MouldCavity>> GetAllAsync(int mouldId)
        {
            return await _context.MouldCavities.Where(m => m.MouldId == mouldId)
                                        .AsNoTracking()
                                        .ToListAsync();
        }

        public async Task SaveAsync(MouldCavity mouldCavity, int companyId)
        {
            var mould = await _context.Moulds.Include(p => p.MouldCavities).FirstAsync(p => p.MouldId == mouldCavity.MouldId);
            var cavityCount = mould.MouldCavities.Count;
            if (mould.CavityCount == null || cavityCount >= mould.CavityCount)
            {
                throw new Exception("Cannot exceed the mould cavity count.");
            }
            else
            {
                if (mouldCavity.CavityId == default)
                {
                    mouldCavity.CreationDate = DateTime.Now;

                    await _context.MouldCavities.AddAsync(mouldCavity);

                    await _auditLogRepository.SaveAsync(mouldCavity.CavityCode
                      , Domain.Entities.Administration.Module.DocumentType.NA
                      , Domain.Entities.Common.AuditLog.CREATE
                      , companyId
                      , mouldCavity.ModifiedUserId.Value);
                }
                else
                {
                    _context.MouldCavities.Attach(mouldCavity);

                    var entry = _context.Entry(mouldCavity);
                    entry.State = EntityState.Modified;
                    entry.Property(p => p.CreationDate).IsModified = false;

                    await _auditLogRepository.SaveAsync(mouldCavity.CavityCode
                      , Domain.Entities.Administration.Module.DocumentType.NA
                      , Domain.Entities.Common.AuditLog.UPDATE
                      , companyId
                      , mouldCavity.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            
        }

        public async Task DeleteAsync(int id, int companyId, int userId)
        {
            var record = await _context.MouldCavities.FindAsync(id);
            _context.MouldCavities.Remove(record);

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.CavityCode
                  , Domain.Entities.Administration.Module.DocumentType.NA
                  , Domain.Entities.Common.AuditLog.DEACTIVATED
                  , companyId
                  , userId);
        }

        public async Task<IEnumerable<MouldCavity>> GetAllByMachineAsync(int machineId)
        {
            return await _context.MouldCavities
                                 .Where(mc => _context.MachineMoulds.Where(mm => mm.MachineId == machineId && mm.ExpiryDate == null)
                                                                    .Select(mm => mm.MouldId)
                                                                    .Contains(mc.MouldId) && mc.ExpiryDate == null)
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        public async Task<IEnumerable<MouldCavity>> GetAllByMachineAndDayLightAsync(int machineId, int dayLightNo)
        {
            return await _context.MouldCavities
                                 .Where(mc => _context.MachineMoulds.Where(mm => mm.MachineId == machineId && mm.DayLightNumber == dayLightNo && mm.ExpiryDate == null)
                                                                    .Select(mm => mm.MouldId)
                                                                    .Contains(mc.MouldId) && mc.ExpiryDate == null)
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        public async Task<MouldCavity> GetByIdAsync(int cavityId)
        {
            return await _context.MouldCavities.Include(mc => mc.Mould.MachineMoulds)
                                               .AsNoTracking()
                                               .FirstOrDefaultAsync(mc => mc.CavityId == cavityId);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MachineMouldsRepository : IMachineMouldsRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IAuditLogRepository _auditLogRepository;

        public MachineMouldsRepository(MarangoniERPContext context, IAuditLogRepository auditLogRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.MachineMould>> GetAllAsync(int companyId, int machineId)
        {
            if (machineId < 1)
                return null;

            var result = from mm in _context.MachineMoulds
                         where mm.MachineId == machineId
                         select new Domain.Entities.Manufacturing.MachineMould
                         {
                             MachineMouldId = mm.MachineMouldId,
                             MachineId = machineId,
                             DayLightNumber = mm.DayLightNumber,
                             MouldId = mm.MouldId
                         };

            if (result.Count() > 0)
                return await result.ToListAsync();
            else
            {
                var list = new List<Domain.Entities.Manufacturing.MachineMould>();

                var machine = await _context.Machines.FindAsync(machineId);

                for (byte i = 1; i <= machine.DayLightCount; i++)
                {
                    var machineMould = new Domain.Entities.Manufacturing.MachineMould
                    {
                        MachineId = machineId,
                        DayLightNumber = i
                    };

                    list.Add(machineMould);
                }

                return list;
            }
        }

        public async Task SaveAsync(List<MachineMould> machineMoulds, int userId)
        {
            var machine = await _context.Machines.FindAsync(machineMoulds[0].MachineId);

            foreach (var machineMould in machineMoulds)
            {
                MachineMould dbMachineMould = await _context.MachineMoulds.FirstOrDefaultAsync(c => c.MachineId == machineMould.MachineId && c.DayLightNumber == machineMould.DayLightNumber);

                if(machineMould.MouldId.HasValue)
                {
                    var duplicateRecord = await _context.MachineMoulds.FirstOrDefaultAsync(p => p.MachineId == machineMould.MachineId && p.DayLightNumber != machineMould.DayLightNumber && p.MouldId == machineMould.MouldId);
                    if(duplicateRecord == null)
                        duplicateRecord = await _context.MachineMoulds.FirstOrDefaultAsync(p => p.MachineId != machineMould.MachineId && p.MouldId == machineMould.MouldId);
                    
                    if (duplicateRecord != null)
                        throw new Exception("Mould already mapped");
                }

                if (dbMachineMould == default)
                {
                    machineMould.CreationDate = DateTime.Now;
                    machineMould.ModifiedUserId = userId;

                    await _context.MachineMoulds.AddAsync(machineMould);
                }
                else
                {
                    dbMachineMould.MouldId = machineMould.MouldId;
                    dbMachineMould.ModifiedUserId = userId;
                }
            }
            
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(machine.MachineCode
                       , Domain.Entities.Administration.Module.DocumentType.Machine
                       , Domain.Entities.Common.AuditLog.UPDATE_MACHINE_MOULDS
                       , machine.CompanyId.Value
                       , userId);
        }

        public async Task RemoveMouldAsync(int id, int userId)
        {
            MachineMould machineMould = await _context.MachineMoulds.Include(p => p.Machine).FirstOrDefaultAsync(c => c.MachineMouldId == id);
            machineMould.MouldId = null;
            machineMould.ModifiedUserId = userId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(machineMould.Machine.MachineCode
                       , Domain.Entities.Administration.Module.DocumentType.Machine
                       , Domain.Entities.Common.AuditLog.UPDATE_MACHINE_MOULDS
                       , machineMould.Machine.CompanyId.Value
                       , userId);
        }

        public async Task ToggleActivationAsync(int machineId, int mouldId, int loggedInUserId)
        {
            MachineMould machineMould = await _context.MachineMoulds.FirstOrDefaultAsync(c => c.MouldId == mouldId && c.MachineId == machineId);

            if (machineMould == default)
            {
                machineMould = new MachineMould();
                machineMould.MouldId = mouldId;
                machineMould.MachineId = machineId;
                machineMould.CreationDate = DateTime.Now;
                machineMould.ModifiedUserId = loggedInUserId;

                await _context.MachineMoulds.AddAsync(machineMould);
            }
            else
            {
                machineMould.ExpiryDate = machineMould.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
                machineMould.ModifiedUserId = loggedInUserId;
            }

            await _context.SaveChangesAsync();
        }

    }
}

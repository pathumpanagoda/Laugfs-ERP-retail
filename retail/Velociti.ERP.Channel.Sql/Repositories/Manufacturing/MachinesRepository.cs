using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MachinesRepository : IMachinesRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public MachinesRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<Machine> FindByIdAsync(int id)
        {
            return await _context.Machines.Include(m => m.MachineLines).FirstOrDefaultAsync(c => c.MachineId == id);
        }
        public async Task<int> FindMaxWorkersPerShiftAsync(int machineId)
        {
            var result = await _context.Machines.FindAsync(machineId);

            return result.MaxNumberWorkers ?? 0;

        }
        public async Task<int> FindMaxWorkersPerShiftByPressLineAsync(int pressLineId)
        {
            var result =  await _context.Machines.OrderByDescending(p => p.MaxNumberWorkers).FirstOrDefaultAsync(c => c.PressLineId == pressLineId && c.ExpiryDate == null);
            return result?.MaxNumberWorkers ?? 0;

        }
        public async Task<IEnumerable<Machine>> GetActiveAllAsync(int companyId)
        {
            return await _context.Machines.AsNoTracking().Where(p => p.CompanyId == companyId && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Machine>> GetActiveMachinesAsync(int companyId)  
        {
            return await _context.Machines
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId 
                && p.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Machine 
                && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Machine>> GetActiveProcessesAsync(int companyId)  
        {
            return await _context.Machines
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId
                && p.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Process
                && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Machine>> GetActiveMachinesByTypeAsync(int companyId, byte type)
        {
            return await _context.Machines
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId
                && p.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Machine
                && p.TypeEnum == type
                && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Machine>> GetActiveMachinesByPressLineAsync(int companyId, int pressLineId)    
        {
            return await _context.Machines
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId
                && p.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Machine
                && p.TypeEnum == (byte)Domain.Entities.Manufacturing.Machine.Type.Press
                && p.PressLineId == pressLineId
                && p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<MachineMould>> GetMachinesMouldsListAsync()
        {
            return await _context.MachineMoulds
                .AsNoTracking()
                .Where(p => p.ExpiryDate == null)
                .Include(ma => ma.Machine)
                .Include(mo => mo.Mould)
                .ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.Machine>> GetAllAsync(int companyId, int userId)
        {
            var result = from q in _context.Machines
                         where q.CompanyId == companyId
                         select new Domain.Entities.Manufacturing.Machine
                         {
                             MachineId = q.MachineId,
                             MachineCode = q.MachineCode,
                             MachineName = q.MachineName,
                             CategoryEnum = q.CategoryEnum,
                             CategoryName = q.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Machine ? "Machine"
                                : q.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Process ? "Process" : "-",
                             StandardRate = q.StandardRate ?? 0,
                             LabourRate = q.LabourRate ?? 0,
                             HandlingTimePerHour = q.HandlingTimePerHour ?? 0,
                             HandlingTimePerUnit = q.HandlingTimePerUnit ?? 0,
                             MaxNumberWorkers = q.MaxNumberWorkers == null ? 0 : q.MaxNumberWorkers,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.Machine
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.ToListAsync();
        }

        public async Task SaveAsync(Machine machine)  
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (machine.MachineId == default)
                {
                    machine.MachineCode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.Machine, machine.CompanyId.Value);
                    machine.CreatedUserId = machine.ModifiedUserId;
                    machine.CreationDate = DateTime.Now;

                    var lines = machine.MachineLines;
                    foreach (var line in lines)
                    {
                        line.CreatedUserId = machine.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.Machines.AddAsync(machine);

                    await _auditLogRepository.SaveAsync(machine.MachineCode
                       , Domain.Entities.Administration.Module.DocumentType.Machine
                       , Domain.Entities.Common.AuditLog.CREATE
                       , machine.CompanyId.Value
                       , machine.ModifiedUserId.Value);

                    Warehous warehouse = new Warehous();
                    warehouse.CompanyId = machine.CompanyId;
                    warehouse.WarehouseCode = machine.MachineCode;
                    warehouse.WarehouseName = machine.MachineName + "- WIP";
                    warehouse.TypeEnum = (byte)Domain.Entities.Inventory.Warehouse.WarehouseType.WIP;
                    warehouse.CreationDate = DateTime.Now;
                    warehouse.ModifiedUserId = machine.ModifiedUserId;

                    await _context.Warehouses.AddAsync(warehouse);

                    await _auditLogRepository.SaveAsync(warehouse.WarehouseCode
                       , Domain.Entities.Administration.Module.DocumentType.Warehouse
                       , Domain.Entities.Common.AuditLog.CREATE
                       , machine.CompanyId.Value
                       , machine.ModifiedUserId.Value);

                    if (machine.CategoryEnum == (byte)Domain.Entities.Manufacturing.Machine.CategoryType.Machine
                        && machine.TypeEnum == (byte)Domain.Entities.Manufacturing.Machine.Type.Press
                        && machine.DayLightCount > 0)
                    {
                        for(byte lineCount = 1; lineCount <= machine.DayLightCount; lineCount++)
                        {
                            MachineMould machineMould = new MachineMould();
                            machineMould.MachineId = machine.MachineId;
                            machineMould.DayLightNumber = lineCount;
                            machineMould.CreationDate = DateTime.Now;
                            machineMould.ModifiedUserId = machine.ModifiedUserId.Value;

                            await _context.MachineMoulds.AddAsync(machineMould);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                else
                {
                    
                    var existingLines = machine.MachineLines.Where(p => p.MachineId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = machine.ModifiedUserId;

                        _context.MachineLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                        _context.Entry(line).Property(p => p.MachineLineId).IsModified = false;
                    }

                    var currentLineIds = machine.MachineLines.Where(p => p.MachineId != 0).Select(p => p.MachineLineId).ToList();
                    var removedLines = _context.MachineLines.Where(p => p.MachineId == machine.MachineId && !currentLineIds.Contains(p.MachineLineId));
                    _context.MachineLines.RemoveRange(removedLines);

                    var newLines = machine.MachineLines.Where(p => p.MachineId == 0);
                    foreach (var line in newLines)
                    {
                        line.MachineId = machine.MachineId;
                        line.CreatedUserId = machine.ModifiedUserId;
                        line.CreationDate = DateTime.Now;

                        await _context.MachineLines.AddAsync(line);
                    }

                    //Machine Components

                    var existingMachineComponentsLines = machine.MachineProductComponents.Where(p => p.MachineId != 0);
                    foreach (var line in existingMachineComponentsLines)
                    {
                        line.ModifiedUserId = machine.ModifiedUserId;

                        _context.MachineProductComponents.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                    }

                    var currentMachineComponentLineIds = machine.MachineProductComponents.Where(p => p.MachineId != 0).Select(p => p.MachineProductComponentId).ToList();
                    var removedMachineComponentLines = _context.MachineProductComponents.Where(p => p.MachineId == machine.MachineId && !currentMachineComponentLineIds.Contains(p.MachineProductComponentId));
                    _context.MachineProductComponents.RemoveRange(removedMachineComponentLines);

                    var newMachineComponentsLines = machine.MachineProductComponents.Where(p => p.MachineId == 0);
                    foreach (var line in newMachineComponentsLines)
                    {
                        line.MachineId = machine.MachineId;
                        line.CreatedUserId = machine.ModifiedUserId;
                    }

                    _context.Machines.Attach(machine);
                    _context.Entry(machine).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(machine.MachineCode
                       , Domain.Entities.Administration.Module.DocumentType.Machine
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , machine.CompanyId.Value
                       , machine.ModifiedUserId.Value);

                    byte maxDayLightCountInDb = 0;
                    var mouldLines = _context.MachineMoulds.OrderByDescending(p => p.DayLightNumber).Where(p => p.MachineId == machine.MachineId && p.ExpiryDate == null);

                    if (mouldLines.Count() > 0)
                        maxDayLightCountInDb = mouldLines.First().DayLightNumber ?? 0;


                    if (machine.DayLightCount > maxDayLightCountInDb)
                    {
                        byte startIndex = (byte)(maxDayLightCountInDb + 1);
                        for (byte lineCount = startIndex; lineCount <= machine.DayLightCount; lineCount++)
                        {
                            MachineMould machineMould = new MachineMould();
                            machineMould.MachineId = machine.MachineId;
                            machineMould.DayLightNumber = lineCount;
                            machineMould.CreationDate = DateTime.Now;
                            machineMould.ModifiedUserId = machine.ModifiedUserId.Value;

                            await _context.MachineMoulds.AddAsync(machineMould);
                            await _context.SaveChangesAsync();

                        }
                    }
                    else if (machine.DayLightCount < maxDayLightCountInDb)
                    {
                        var removedMachineMouldLines = _context.MachineMoulds.Where(p => p.MachineId == machine.MachineId && p.DayLightNumber > machine.DayLightCount);
                        _context.MachineMoulds.RemoveRange(removedMachineMouldLines);
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }

        public async Task ToggleActivationAsync(int machineId, int modifiedUserId, int companyId)  
        {
            try
            {
                Machine machine = await _context.Machines.FirstAsync(p => p.MachineId == machineId);
                
                machine.ExpiryDate = machine.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
                machine.ModifiedUserId = modifiedUserId;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}

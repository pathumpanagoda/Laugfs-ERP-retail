using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class DepartmentRepository : IDepartmentsRepository
    {
        private readonly MarangoniERPContext _context;

        public DepartmentRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<Department> FindByCodeAsync(string code)
        {
            return await _context.Departments.FirstOrDefaultAsync(c => c.DepaortmentCode == code);
        }

        public async Task<Department> FindByIdAsync(int departmentId)
        {
            return await _context.Departments.FirstOrDefaultAsync(c => c.DepartmentId == departmentId);
        }

        public async Task<IEnumerable<Department>> GetActiveAllAsync(int companyId)
        {
            if (companyId > 0)
                return await _context.Departments.Where(p => p.ExpiryDate == null && p.CompanyId == companyId).ToListAsync();
            else
                return await _context.Departments.Where(p => p.ExpiryDate == null).ToListAsync();
        }

        public async Task<IEnumerable<Department>> GetForAssignUserAsync(int userId, int companyId)
        {
            var result = from c in _context.Departments
                         join uc in _context.UserDepartments on new { A = c.DepartmentId, B = userId } equals new { A = uc.DepartmentId, B = uc.UserId } into uc_join
                         from uc in uc_join.DefaultIfEmpty()
                         where uc == null
                            && c.CompanyId == companyId
                            && c.ExpiryDate == null
                         select c;

            return await result.ToListAsync();
        }

        public async Task<Department> GetDefaultDepartmentAsync(int userId, int companyId)
        {
            var department = await _context.UserDepartments.Include(p => p.Department).Where(p => p.UserId == userId && p.IsDefault == true && p.ExpiryDate == null).Select(p => p.Department).FirstAsync();

            return department;
        }

        public async Task SaveAsync(Department department)
        {
            if (department.DepartmentId == default)
            {
                department.CreationDate = DateTime.Now;
                await _context.Departments.AddAsync(department);
            }
            else
            {
                _context.Departments.Attach(department);
                _context.Entry(department).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int departmentId, int? modifiedUserId)
        {
            Department department = await _context.Departments.FirstAsync(d => d.DepartmentId == departmentId);

            department.ExpiryDate = department.ExpiryDate == null ? DateTime.Now : (DateTime?) null;
            department.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}

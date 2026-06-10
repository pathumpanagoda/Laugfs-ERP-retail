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
    public class MouldProductsRepository : IMouldProductsRepository
    {
        private readonly MarangoniERPContext _context;
        private readonly IAuditLogRepository _auditLogRepository;

        public MouldProductsRepository(MarangoniERPContext context, IAuditLogRepository auditLogRepository)
        {
            _context = context;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.MouldProduct>> GetAllAsync(int companyId, int mouldId)
        {
            var result = from p in _context.Products
                         join mp in _context.MouldProducts on new { A = p.ProductId, B = mouldId} equals new { A = mp.ProductId, B = mp.MouldId } into mp_join
                         from mp in mp_join.DefaultIfEmpty()
                         join m in _context.Moulds on mp.MouldId equals m.MouldId into m_join
                         from m in m_join.DefaultIfEmpty()
                         where p.CompanyId == companyId
                            && (m.CompanyId == null || m.CompanyId == companyId)
                            && p.ExpiryDate == null
                            && p.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.FinishedGoods
                         select new Domain.Entities.Manufacturing.MouldProduct
                         {
                             ProductId = p.ProductId,
                             MouldId = mp.MouldId,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             StatusName = mp.MouldId == 0 ? "Unassigned"
                                : mp.MouldId > 0 && mp.ExpiryDate == null ? "Assigned" : "Unassigned",
                             CreationDate = mp.CreationDate,
                             ExpiryDate = mp.MouldId == 0 ? DateTime.Now : mp.ExpiryDate
                         };
            return await result.ToListAsync();
        }

        public async Task ToggleActivationAsync(int mouldId, int productId, int loggedInUserId)
        {
            MouldProduct mouldProduct = await _context.MouldProducts.FirstOrDefaultAsync(c => c.MouldId == mouldId && c.ProductId == productId);

            if (mouldProduct == default)
            {
                mouldProduct = new MouldProduct();
                mouldProduct.MouldId = mouldId;
                mouldProduct.ProductId = productId;
                mouldProduct.CreationDate = DateTime.Now;
                mouldProduct.ModifiedUserId = loggedInUserId;
                await _context.MouldProducts.AddAsync(mouldProduct);
            }
            else
            {
                mouldProduct.ExpiryDate = mouldProduct.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
                mouldProduct.ModifiedUserId = loggedInUserId;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CanAddProductToMachineAsync(int? machineId, int? productId, byte dayLightNumber)
        {
            return await _context.MachineMoulds.AnyAsync(mm => mm.MachineId == machineId 
                                                                && mm.DayLightNumber == dayLightNumber
                                                                && mm.Mould.MouldProducts.Any(mp => mp.ProductId == productId));
        }
    }
}

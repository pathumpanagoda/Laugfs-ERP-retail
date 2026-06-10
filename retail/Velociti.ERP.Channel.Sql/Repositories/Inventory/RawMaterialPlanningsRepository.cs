using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using static Retail.ERP.Domain.Entities.Administration.Module;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Microsoft.Data.SqlClient;
using Dapper;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class RawMaterialPlanningsRepository : IRawMaterialPlanningsRepository    
    {
        private readonly MarangoniERPContext _context;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductRepository _productRepository;

        public RawMaterialPlanningsRepository(MarangoniERPContext context, IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IProductRepository productRepository)
        {
            _context = context;
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _productRepository = productRepository;
        }

        public async Task<RawMaterialPlanning> GetByIdAsync(int rawMaterialPlanningId)
        {
            return await _context.RawMaterialPlannings.Include(stl => stl.Product).FirstAsync(st => st.RawMaterialPlanningId == rawMaterialPlanningId);
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.RawMaterialPlanning>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.RawMaterialPlannings
                         join p in _context.Products on q.ProductId equals p.ProductId
                         where q.CompanyId == companyId
                            && q.Date >= startDate
                            && q.Date < endDate
                         select new Domain.Entities.Inventory.RawMaterialPlanning
                         {
                             CompanyId = q.CompanyId,
                             RawMaterialPlanningId = q.RawMaterialPlanningId,
                             Date = q.IsMonth == false ? q.Date : null,
                             IsMonth = q.IsMonth,
                             Month = q.IsMonth == true ? q.Date : null,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             Consumption = q.Consumption,
                             CreationDate = q.CreationDate,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.OrderByDescending(p => p.Date).ThenByDescending(p => p.RawMaterialPlanningId).ToListAsync();
        }
        public async Task<IEnumerable<RawMaterialPlanning>> GetAllRawMaterialPlanningsAsync(bool isMonth, DateTime date)
        {
            return await _context.RawMaterialPlannings.Where(p => p.IsMonth == isMonth && p.Date == date).AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.IRawMaterialPlanning>> GetAllUploadedroductsAsync(int userId)
        {
            var result = from r in _context.IRawMaterialPlannings
                         where r.ModifiedUserId == userId
                         select new Domain.Entities.Inventory.IRawMaterialPlanning
                         {
                             ProductCode = r.ProductCode,
                             ProductName = r.ProductName,
                             IsMonth = r.IsMonth,
                             Date = r.Date,
                             Consumption = r.Consumption
                         };

            return await result.ToListAsync();

        }
        public void UploadSaveAsync(List<Domain.Entities.Inventory.RawMaterialPlanning> rawMaterialPlanningList)  
        {
            if (rawMaterialPlanningList.Count() > 0)
            {
                try
                {
                    _context.Database.ExecuteSqlRaw("DELETE FROM [inv].[I_RawMaterialPlannings] WHERE ModifiedUserId = " + rawMaterialPlanningList.First().ModifiedUserId);

                    foreach (var rmp in rawMaterialPlanningList)  
                    {
                        var rows = _context.Database.ExecuteSqlRaw(
                                    "INSERT INTO [inv].[I_RawMaterialPlannings](ProductCode,ProductName,IsMonth,Date,Consumption,CreationDate,ModifiedUserId) VALUES(@ProductCode,@ProductName,@IsMonth,@Date,@Consumption,@CreationDate,@ModifiedUserId)"
                                    , new SqlParameter("@ProductCode", rmp.ProductCode)
                                    , new SqlParameter("@ProductName", rmp.ProductName)
                                    , new SqlParameter("@IsMonth", rmp.IsMonth)
                                    , new SqlParameter("@Date", rmp.Date)
                                    , new SqlParameter("@Consumption", rmp.Consumption)
                                    , new SqlParameter("@CreationDate", DateTime.Now)
                                    , new SqlParameter("@ModifiedUserId", rmp.ModifiedUserId)
                                );
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public async Task SaveAsync(int companyId, bool isMonth, DateTime date, int modifiedUserId)
        {
            try
            {
                List<RawMaterialPlanning> rmpLines = new List<RawMaterialPlanning>();  

                List<IRawMaterialPlanning> lines = await _context.IRawMaterialPlannings.Where(p => p.ModifiedUserId == modifiedUserId).AsNoTracking().ToListAsync();

                if (lines.Count() > 0)
                {
                    foreach (var line in lines)
                    {
                        Product product = _context.Products.FirstOrDefault(p => p.ProductCode == line.ProductCode && p.ExpiryDate == null);

                        if (product == null)
                            throw new Exception($"Invalid product code: {line.ProductCode}");
                        if (line.Consumption == null || line.Consumption < 0)
                            throw new Exception($"Invalid consumption for product: {product.ProductDescription}");

                        RawMaterialPlanning rmPlanning = _context.RawMaterialPlannings.Include(p => p.Product).FirstOrDefault(p => p.ProductId == product.ProductId
                                                                       && p.CompanyId == companyId
                                                                       && p.IsMonth == line.IsMonth
                                                                       && p.Date.Value.Date == line.Date.Value.Date);

                        RawMaterialPlanning rawMaterialPlanning = new RawMaterialPlanning();

                        rawMaterialPlanning.CompanyId = companyId;
                        rawMaterialPlanning.IsMonth = isMonth;
                        rawMaterialPlanning.Date = date;
                        rawMaterialPlanning.ProductId = product.ProductId;
                        rawMaterialPlanning.Consumption = line.Consumption;
                        rawMaterialPlanning.CreationDate = DateTime.Now;
                        rawMaterialPlanning.ModifiedUserId = line.ModifiedUserId;

                        rmpLines.Add(rawMaterialPlanning);

                    }
                }

                _context.RawMaterialPlannings.AddRange(rmpLines);
                await _context.SaveChangesAsync();
                _context.Database.ExecuteSqlRaw("DELETE FROM [inv].[I_RawMaterialPlannings] WHERE ModifiedUserId = " + modifiedUserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

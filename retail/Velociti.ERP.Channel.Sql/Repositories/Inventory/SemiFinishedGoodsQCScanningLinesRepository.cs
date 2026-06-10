using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using System.Transactions;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class SemiFinishedGoodsQCScanningLinesRepository : ISemiFinishedGoodsQCScanningLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public SemiFinishedGoodsQCScanningLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine>> GetAsync(int semiFinishedGoodsQcscanningId)
        {
            var result = from q in _context.SemiFinishedGoodsQcscanningLines
                         join p in _context.Qcparameters on q.ParameterId equals p.ParameterId
                         where q.SemiFinishedGoodsQcscanningId == semiFinishedGoodsQcscanningId
                            && q.ExpiryDate == null
                         select new Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine
                         {
                             GeneratedId = q.SemiFinishedGoodsQcscanningLineId.ToString(),
                             SemiFinishedGoodsQcscanningLineId = q.SemiFinishedGoodsQcscanningLineId,
                             SemiFinishedGoodsQcscanningId = q.SemiFinishedGoodsQcscanningId,
                             ParameterId = q.ParameterId,
                             ParameterName = p.ParameterDescription,
                             UnitOfMesureName = p.UnitOfMeasure,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.Pass ? "Passed"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine.Status.Fail ? "Failed" : "-",
                             Value = q.Value,
                             ExpiryDate = q.ExpiryDate
                         };

            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine>> GetAllAsync(int semiFinishedGoodsQcscanningId, int productId, int companyId)
        {
            var result = from qm in _context.QcparameterMappings
                         join p in _context.Qcparameters on qm.ParameterId equals p.ParameterId
                         join ql in _context.SemiFinishedGoodsQcscanningLines on new { qm.ParameterId, semiFinishedGoodsQcscanningId } equals new { ql.ParameterId, semiFinishedGoodsQcscanningId = ql.SemiFinishedGoodsQcscanningId } into ql_join
                         from ql in ql_join.DefaultIfEmpty()                         
                         where qm.ProductId == productId 
                            && p.CompanyId == companyId
                            && qm.ExpiryDate == null
                        orderby p.ParameterSequence
                         select new Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine
                         {
                             ParameterId = qm.ParameterId,
                             ParameterName = p.ParameterDescription,
                             UnitOfMesureName = p.UnitOfMeasure,
                             ParameterSequence = p.ParameterSequence ?? 99999,
                             Value = ql.Value,
                             ExpiryDate = qm.ExpiryDate
                         };

            return await result.OrderBy(p => p.ParameterSequence).ToListAsync();
        }

    }
}

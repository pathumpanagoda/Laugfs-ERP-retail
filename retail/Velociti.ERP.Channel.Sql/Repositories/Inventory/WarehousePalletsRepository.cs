using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class WarehousePalletsRepository : IWarehousePalletsRepository
    {
        private readonly MarangoniERPContext _context;

        public WarehousePalletsRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<WarehousePallet> GetByBarcodeAsync(string barcode, int companyId)
        {
            var warehousePallet = await _context.WarehousePallets.Where(p => p.CompanyId == companyId && p.WarehousePalletCode == barcode).FirstOrDefaultAsync();

            return warehousePallet;
        }

        public async Task<List<WarehousePallet>> GenerateBarcodesAsync(int companyId, int qty, string location)
        {
            var currentDate = DateTime.Today;

            var lastRecord = _context.WarehousePallets.Where(p => p.CreationDate == currentDate && p.CompanyId == companyId).OrderByDescending(p => p.SequenceNumber).Take(1);
            int nextSeqNumber = 1;
            if (lastRecord.Count() > 0)
                nextSeqNumber = lastRecord.FirstAsync().Result.SequenceNumber.Value + 1;

            var list = new List<WarehousePallet>();

            int index = 1;
            while (index <= qty)
            {
                var barcode = new WarehousePallet();
                barcode.CompanyId = companyId;
                barcode.CreationDate = currentDate;
                barcode.SequenceNumber = nextSeqNumber;
                barcode.WarehousePalletCode = $"{currentDate.ToString("ddMMyy")}{nextSeqNumber.ToString().PadLeft(3, '0')}";
                barcode.IsBarcodePrinted = true;
                barcode.GeneratedLocation = location;

                _context.WarehousePallets.Add(barcode);
                await _context.SaveChangesAsync();

                nextSeqNumber++;
                index++;

                list.Add(barcode);
            }

            return list;
        }

        public async Task GeneratePalletBarcodesAsync(int qty, int companyId, int userId)
        {
            var currentDate = DateTime.Today;

            var lastRecord = _context.WarehousePallets.Where(p => p.CreationDate == currentDate && p.CompanyId == companyId).OrderByDescending(p => p.SequenceNumber).Take(1);
            int nextSeqNumber = 1;
            if (lastRecord.Count() > 0)
                nextSeqNumber = lastRecord.FirstAsync().Result.SequenceNumber.Value + 1;

            int index = 1;
            while (index <= qty)
            {
                var barcode = new WarehousePallet();
                barcode.CompanyId = companyId;
                barcode.CreationDate = currentDate;
                barcode.ModifiedUserId = userId;
                barcode.SequenceNumber = nextSeqNumber;
                barcode.WarehousePalletCode = $"{currentDate.ToString("ddMMyy")}{nextSeqNumber.ToString().PadLeft(3, '0')}";
                barcode.IsBarcodePrinted = false;

                _context.WarehousePallets.Add(barcode);

                nextSeqNumber++;
                index++;
            }

            await _context.SaveChangesAsync();
        }

    }
}

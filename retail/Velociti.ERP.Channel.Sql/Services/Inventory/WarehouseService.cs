using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IDepartmentsRepository _departmentsRepository;
        private readonly IMapper _mapper;

        public WarehouseService(
            IWarehouseRepository warehouseRepository,
            IDepartmentsRepository departmentsRepository,
            IMapper mapper)
        {
            _warehouseRepository = warehouseRepository;
            _departmentsRepository = departmentsRepository;
            _mapper = mapper;
        }
        public async Task<Response<IEnumerable<Warehouse>>> GetAllAsync(int companyId)
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetAllAsync(companyId);
            IEnumerable<Warehouse> dataItems = _mapper.Map<IEnumerable<Warehouse>>(items);

            return new Response<IEnumerable<Warehouse>>() { Data = dataItems };
        }
public async Task<Response<IEnumerable<Warehouse>>> GetAllByCustomerIdAsync(int customerId)
        {
            //IEnumerable<Model.Warehous> items = await _warehouseRepository.GetAllAsync(customerId);
            //IEnumerable<Warehouse> dataItems = ;
            //dataItems = dataItems.Where(w => w.WarehouseId == customer.WarehouseId);
            IList<Warehouse> dataItems = new List<Warehouse>();

            return new Response<IEnumerable<Warehouse>>() { Data = dataItems };
        }

		public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, bool isAllWarehouses)
		{
			var items = await _warehouseRepository.GetActiveAllWithOutWIPAsync(companyId) ?? new List<Model.Warehous>();

			if (items == null || !items.Any())
			{
				return Enumerable.Empty<ShortList>(); // Prevent null issues
			}

			var dataItems = _mapper?.Map<IEnumerable<ShortList>>(items) ?? new List<ShortList>();

			return dataItems.OrderBy(p => p.Description);
		}


		public async Task<IEnumerable<ShortList>> GetShortListWithWIPAsync(int companyId, bool isAllWarehouses)
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetActiveAllAsync(companyId);

            if (!isAllWarehouses)
            {
                items = items.Where(p => p.TypeEnum != (byte)Warehouse.WarehouseType.Virtual); //no need to show virtual warehouses
            }

            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems.OrderBy(p => p.Description);
        }

        public async Task<IEnumerable<ShortList>> GetComapnyDepartmentShortList(int companyId, int departmentId)
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetActiveAllWithOutWIPAsync(companyId);
            var department = await _departmentsRepository.FindByIdAsync(departmentId);
            items = items.Where(p => p.WarehouseId == department.WarehouseId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems.OrderBy(p => p.Description);
        }

        public async Task<IEnumerable<ShortList>> GetShortListByNatureAsync(int companyId, Warehouse.WarehouseNature warehouseNature)
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetActiveAllWithOutWIPAsync(companyId);
            items = items.Where(p => p.NatureEnum == (byte)warehouseNature);

            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems.OrderBy(p => p.Description);
        }

        public async Task<IEnumerable<ShortList>> GetSemiFinishedGoodsShortListAsync(int companyId)  
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetActiveAllWithOutWIPAsync(companyId);
            items = items.Where(p => p.TypeEnum != (byte)Warehouse.WarehouseType.Virtual && p.NatureEnum == (byte)Warehouse.WarehouseNature.SemiFinishedGoods); //no need to show virtual warehouses

            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems.OrderBy(p => p.Description);
        }

        public async Task<IEnumerable<ShortList>> GetFinishedGoodsShortListAsync(int companyId)
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetActiveAllWithOutWIPAsync(companyId);
            items = items.Where(p => p.NatureEnum == (byte)Warehouse.WarehouseNature.FinishedGoods); 

            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems.OrderBy(p => p.Description);
        }
        public async Task<IEnumerable<ShortList>> GetShortListVirtualPhysicalAsync(int companyId)
        {
            IEnumerable<Model.Warehous> items = await _warehouseRepository.GetActiveAllWithOutWIPAsync(companyId);
            items = items.Where(p => p.TypeEnum == (byte)Warehouse.WarehouseType.Virtual || p.TypeEnum == (byte)Warehouse.WarehouseType.Physical); 
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems.OrderBy(p => p.Description);
        }

        public async Task SaveAsync(Warehouse warehouse)
        {
            await _warehouseRepository.SaveAsync(_mapper.Map<Model.Warehous>(warehouse));
        }

        public async Task ToggleActivationAsync(int warehouseId, int modifiedUserId)
        {
            await _warehouseRepository.ToggleActivationAsync(warehouseId, modifiedUserId);
        }

        public async Task<ShortList> GetShortListByCodeAndCompanyAsync(string code, int companyId)
        {
            return _mapper.Map<ShortList>(await _warehouseRepository.FindByCodeAndCompany(code, companyId));
        }
    }
}

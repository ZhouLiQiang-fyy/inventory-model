using ZR.Model;
using ZR.ServiceCore.Inventory.Models;
using ZR.ServiceCore.Inventory.Models.Dto;

namespace ZR.ServiceCore.Inventory.Services.Iservices
{
    public interface IInventoryService : IBaseService<T_ENG_BOM>
    {
        /// <summary>
        /// 查询库存模型，有BOM
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <param name="pagerInfo"></param>
        /// <returns></returns>
        public PagedInfo<InventoryModelDto> GetInventoryModelHaveBomList(List<OrderDto> orderDtos, PagerInfo pagerInfo);

        /// <summary>
        /// 导出到excel
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <returns></returns>
        public List<InventoryModelDto> ExportToExcelHaveBom(List<OrderDto> orderDtos);
    }
}

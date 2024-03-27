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
        public PagedInfo<InventoryModelHaveBomDto> GetInventoryModelHaveBomList(List<OrderDto> orderDtos, PagerInfo pagerInfo);

        /// <summary>
        /// 导出到excel
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <returns></returns>
        public List<InventoryModelHaveBomDto> ExportToExcelHaveBom(List<OrderDto> orderDtos);

        /// <summary>
        /// 获取无BOM查询下拉数据源
        /// </summary>
        /// <returns></returns>
        public object GetDropDownListNotHaveBom();

        /// <summary>
        /// 查询无BOM库存模型
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="pagerInfo"></param>
        /// <returns></returns>
        public PagedInfo<InventoryModelNotHaveBomDto> GetNotHaveBomInventoryModelList(NotHaveBomDto dto, PagerInfo pagerInfo);
    }
}

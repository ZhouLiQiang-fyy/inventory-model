using Microsoft.AspNetCore.Mvc;
using ZR.Admin.WebApi.Filters;
using ZR.Model;
using ZR.ServiceCore.Inventory.Services.Iservices;
using ZR.ServiceCore.Inventory.Models.Dto;
using Newtonsoft.Json;

namespace ZR.Admin.WebApi.Controllers.Inventory
{
    /// <summary>
    /// 库存模型管理
    /// </summary>
    [Verify]
    [Route("inventory")]
    [ApiExplorerSettings(GroupName = "inventory")]
    public class InventoryController : BaseController
    {
        private readonly IInventoryService InventoryModelService;
        public InventoryController(IInventoryService inventoryModelService)
        {
            InventoryModelService = inventoryModelService;
        }

        /// <summary>
        /// 查询库存模型，有BOM
        /// </summary>
        /// <param name="orderDtoStr"></param>
        /// <param name="pagerInfo"></param>
        /// <returns></returns>
        [HttpGet("GetInventoryModelHaveBomList")]
        public IActionResult GetInventoryModelHaveBomList(string orderDtoStr, [FromQuery] PagerInfo pagerInfo)
        {
            if (string.IsNullOrEmpty(orderDtoStr))
            {
                return ToResponse(ApiResult.Error(101, "请求参数为空，请新增查询条件！"));
            }

            List<OrderDto> orderDtos = JsonConvert.DeserializeObject<List<OrderDto>>(orderDtoStr);

            var list = InventoryModelService.GetInventoryModelHaveBomList(orderDtos, pagerInfo);

            return SUCCESS(list, TIME_FORMAT_FULL);
        }

        /// <summary>
        /// 导出有BOM库存模型
        /// </summary>
        /// <returns></returns>
        [HttpGet("ExportToExcelHaveBom")]
        public IActionResult ExportToExcelHaveBom(string orderDtoStr)
        {
            if (string.IsNullOrEmpty(orderDtoStr))
            {
                return ToResponse(ApiResult.Error(101, "请求参数为空！"));
            }

            List<OrderDto> orderDtos = JsonConvert.DeserializeObject<List<OrderDto>>(orderDtoStr);

            var list = InventoryModelService.ExportToExcelHaveBom(orderDtos);

            string sFileName = ExportExcel(list, "有BOM库存模型", "有BOM库存模型");
            return SUCCESS(new { path = "/export/" + sFileName, fileName = sFileName });
        }

        /// <summary>
        /// 获取无BOM查询下拉数据源
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetDropDownListNotHaveBom")]
        public IActionResult GetDropDownListNotHaveBom()
        {
            var data = InventoryModelService.GetDropDownListNotHaveBom();

            return SUCCESS(data);
        }

        /// <summary>
        /// 查询无BOM库存模型
        /// </summary>
        /// <param name="notHaveBomDtoStr"></param>
        /// <param name="pagerInfo"></param>
        /// <returns></returns>
        [HttpGet("GetNotHaveBomInventoryModelList")]
        public IActionResult GetNotHaveBomInventoryModelList(string notHaveBomDtoStr, [FromQuery] PagerInfo pagerInfo)
        {
            if (string.IsNullOrEmpty(notHaveBomDtoStr))
            {
                return ToResponse(ApiResult.Error(101, "请求参数为空，请新增查询条件！"));
            }

            List<NotHaveBomDto> dtos = JsonConvert.DeserializeObject<List<NotHaveBomDto>>(notHaveBomDtoStr);

            var list = InventoryModelService.GetNotHaveBomInventoryModelList(dtos, pagerInfo);

            return SUCCESS(list);
        }

        /// <summary>
        /// 导出无BOM库存模型
        /// </summary>
        /// <returns></returns>
        [HttpGet("ExportToExcelNotHaveBom")]
        public IActionResult ExportToExcelNotHaveBom(string notHaveBomDtoStr)
        {
            if (string.IsNullOrEmpty(notHaveBomDtoStr))
            {
                return ToResponse(ApiResult.Error(101, "请求参数为空！"));
            }

            List<NotHaveBomDto> dtos = JsonConvert.DeserializeObject<List<NotHaveBomDto>>(notHaveBomDtoStr);

            var list = InventoryModelService.ExportToExcelNotHaveBom(dtos);

            string sFileName = ExportExcel(list, "无BOM库存模型", "无BOM库存模型");
            return SUCCESS(new { path = "/export/" + sFileName, fileName = sFileName });
        }
    }
}

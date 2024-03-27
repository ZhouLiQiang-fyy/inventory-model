using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models.Dto
{
    /// <summary>
    /// 库存模型无BOM
    /// </summary>
    public class InventoryModelNotHaveBomDto
    {
        /// <summary>
        /// 组织
        /// </summary>
        public string Organization {  get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        public string Warehouse {  get; set; }
        /// <summary>
        /// 物料组别
        /// </summary>
        public string MaterialGroup { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string Material { get; set; }
        /// <summary>
        /// 物料描述
        /// </summary>
        public string MaterialName { get; set; }
        /// <summary>
        /// 规格型号
        /// </summary>
        public string SpecificationAndModel { get; set; }
        /// <summary>
        /// 是否呆滞
        /// </summary>
        public string IsDull {  get; set; }
        /// <summary>
        /// 物料属性
        /// </summary>
        public string MaterialAttribute { get; set; }
        /// <summary>
        /// 存货类别
        /// </summary>
        public string InventoryCategory { get; set; }
        /// <summary>
        /// 库存数量
        /// </summary>
        public decimal? InventoryQty { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit {  get; set; }
        /// <summary>
        /// 入库日期
        /// </summary>
        public string EntryTime { get; set; }
    }
}

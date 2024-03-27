using MiniExcelLibs.Attributes;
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
        [ExcelColumnName("组织")]
        public string Organization {  get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        [ExcelColumnName("仓库")]
        public string Warehouse {  get; set; }
        /// <summary>
        /// 物料组别
        /// </summary>
        [ExcelColumnName("物料组别")]
        public string MaterialGroup { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        [ExcelColumnName("物料编码")]
        public string Material { get; set; }
        /// <summary>
        /// 物料描述
        /// </summary>
        [ExcelColumnName("物料描述")]
        public string MaterialName { get; set; }
        /// <summary>
        /// 规格型号
        /// </summary>
        [ExcelColumnName("规格型号")]
        public string SpecificationAndModel { get; set; }
        /// <summary>
        /// 是否呆滞
        /// </summary>
        [ExcelColumnName("是否呆滞")]
        public string IsDull {  get; set; }
        /// <summary>
        /// 物料属性
        /// </summary>
        [ExcelColumnName("物料属性")]
        public string MaterialAttribute { get; set; }
        /// <summary>
        /// 存货类别
        /// </summary>
        [ExcelColumnName("存货类别")]
        public string InventoryCategory { get; set; }
        /// <summary>
        /// 库存数量
        /// </summary>
        [ExcelColumnName("库存数量")]
        public decimal? InventoryQty { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        [ExcelColumnName("单位")]
        public string Unit {  get; set; }
        ///// <summary>
        ///// 入库日期
        ///// </summary>
        //public string EntryTime { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models.Dto
{
    /// <summary>
    /// 无BOM查询入参
    /// </summary>
    public class NotHaveBomDto
    {
        /// <summary>
        /// 物料分组
        /// </summary>
        public int? MaterialGroup {  get; set; }
        /// <summary>
        /// 物料描述或规格型号
        /// </summary>
        public string MaterialModel { get; set; }
        /// <summary>
        /// 物料属性
        /// </summary>
        public string MaterialAttribute {  get; set; }
        /// <summary>
        /// 存货类别
        /// </summary>
        public int? InventoryCategory {  get; set; }
    }
}

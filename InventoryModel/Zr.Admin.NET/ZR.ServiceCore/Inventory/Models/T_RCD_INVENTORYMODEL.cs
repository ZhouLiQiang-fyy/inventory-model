using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 有BOM库存模型查询结果记录表
    ///</summary>
    [SugarTable("T_RCD_INVENTORYMODEL")]
    [Tenant("0")]
    public class T_RCD_INVENTORYMODEL
    {
        /// <summary>
        /// 主键 
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true)]
        public string Id { get; set; }
        /// <summary>
        /// 分组ID 
        ///</summary>
        [SugarColumn(ColumnName = "GroupID")]
        public string GroupID { get; set; }
        /// <summary>
        /// 层级 
        ///</summary>
        [SugarColumn(ColumnName = "TreeIndex")]
        public int? TreeIndex { get; set; }
        /// <summary>
        /// 物料编码 
        ///</summary>
        [SugarColumn(ColumnName = "Material")]
        public string Material { get; set; }
        /// <summary>
        /// 物料描述 
        ///</summary>
        [SugarColumn(ColumnName = "MaterialName")]
        public string MaterialName { get; set; }
        /// <summary>
        /// 是否呆滞 
        ///</summary>
        [SugarColumn(ColumnName = "IsDull")]
        public string IsDull { get; set; }
        /// <summary>
        /// 需求总量 
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "TotalDemand")]
        public decimal? TotalDemand { get; set; }
        /// <summary>
        /// 库存数量 
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "InventoryQty")]
        public decimal? InventoryQty { get; set; }
        /// <summary>
        /// 单件用量 
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "Menge")]
        public decimal? Menge { get; set; }
        /// <summary>
        /// 单价 
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "UnitPrice")]
        public decimal? UnitPrice { get; set; }
        /// <summary>
        /// 单位 
        ///</summary>
        [SugarColumn(ColumnName = "Unit")]
        public string Unit { get; set; }
        /// <summary>
        /// 仓库 
        ///</summary>
        [SugarColumn(ColumnName = "Warehouse")]
        public string Warehouse { get; set; }
        /// <summary>
        /// 组织 
        ///</summary>
        [SugarColumn(ColumnName = "Organization")]
        public string Organization { get; set; }
        /// <summary>
        /// 入库时间 
        ///</summary>
        [SugarColumn(ColumnName = "EntryTime")]
        public string EntryTime { get; set; }
        /// <summary>
        /// 额外采购数量 
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "AdditionalPurchaseQuantity")]
        public decimal? AdditionalPurchaseQuantity { get; set; }
        /// <summary>
        /// 额外采购费用 
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "AdditionalPurchaseCost")]
        public decimal? AdditionalPurchaseCost { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        [SugarColumn(ColumnName = "CreateUser")]
        public string CreateUser {  get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "CreateTime")]
        public DateTime? CreateTime { get; set; }
    }
}

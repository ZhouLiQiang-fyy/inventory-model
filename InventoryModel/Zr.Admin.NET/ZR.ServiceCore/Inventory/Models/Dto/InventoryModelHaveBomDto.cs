using MiniExcelLibs.Attributes;

namespace ZR.ServiceCore.Inventory.Models.Dto
{
    /// <summary>
    /// 库存模型有BOM
    /// </summary>
    public class InventoryModelHaveBomDto
    {
        /// <summary>
        /// 层级
        /// </summary>
        [ExcelColumnName("层级")]
        [ExcelColumnWidth(10)]
        public int TreeIndex { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        [ExcelColumnName("物料编码")]
        [ExcelColumnWidth(15)]
        public string Material {  get; set; }
        /// <summary>
        /// 物料描述
        /// </summary>
        [ExcelColumnName("物料描述")]
        [ExcelColumnWidth(30)]
        public string MaterialName {  get; set; }
        /// <summary>
        /// 是否呆滞
        /// </summary>
        [ExcelColumnName("是否呆滞")]
        [ExcelColumnWidth(15)]
        public string IsDull { get; set; }
        /// <summary>
        /// 需求总量
        /// </summary>
        [ExcelColumnName("需求总量")]
        [ExcelColumnWidth(15)]
        public decimal? TotalDemand { get; set; }
        /// <summary>
        /// 库存数量
        /// </summary>
        [ExcelColumnName("库存数量")]
        [ExcelColumnWidth(15)]
        public decimal? InventoryQty { get; set; }
        /// <summary>
        /// 单件用量
        /// </summary>
        [ExcelColumnName("单件用量")]
        [ExcelColumnWidth(15)]
        public decimal? Menge {  get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        [ExcelColumnName("单价")]
        [ExcelColumnWidth(15)]
        public decimal? UnitPrice {  get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        [ExcelColumnName("单位")]
        [ExcelColumnWidth(15)]
        public string Unit {  get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        [ExcelColumnName("仓库")]
        [ExcelColumnWidth(20)]
        public string Warehouse {  get; set; }
        /// <summary>
        /// 组织
        /// </summary>
        [ExcelColumnName("组织")]
        [ExcelColumnWidth(45)]
        public string Organization {  get; set; }
        /// <summary>
        /// 入库时间
        /// </summary>
        [ExcelColumnName("入库时间")]
        [ExcelColumnWidth(15)]
        public string EntryTime {  get; set; }
        /// <summary>
        /// 额外采购数量
        /// </summary>
        [ExcelColumnName("额外采购数量")]
        [ExcelColumnWidth(20)]
        public decimal? AdditionalPurchaseQuantity {  get; set; }
        /// <summary>
        /// 额外采购费用
        /// </summary>
        [ExcelColumnName("额外采购费用")]
        [ExcelColumnWidth(20)]
        public decimal? AdditionalPurchaseCost { get; set; }
        /// <summary>
        /// 子数据
        /// </summary>
        [ExcelIgnore(true)]
        public List<InventoryModelHaveBomDto> Children {  get; set; }
    }
}

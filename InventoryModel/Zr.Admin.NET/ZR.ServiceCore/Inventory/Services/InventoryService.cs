using Infrastructure;
using Infrastructure.Attribute;
using ZR.Model;
using ZR.Repository;
using ZR.ServiceCore.Inventory.Models;
using ZR.ServiceCore.Inventory.Models.Dto;
using ZR.ServiceCore.Inventory.Services.Iservices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ZR.ServiceCore.Inventory.Services
{
    [AppService(ServiceType = typeof(IInventoryService), ServiceLifetime = LifeTime.Transient)]
    public class InventoryService : BaseService<T_ENG_BOM>, IInventoryService
    {
        /// <summary>
        /// 查询库存模型，有BOM
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <param name="pagerInfo"></param>
        /// <returns></returns>
        public PagedInfo<InventoryModelDto> GetInventoryModelHaveBomList(List<OrderDto> orderDtos, PagerInfo pagerInfo)
        {
            List<InventoryModelDto> datas = GetInventoryModels(orderDtos);

            InsertRecordHaveBom(datas);

            return datas.ListToPage(pagerInfo);
        }

        /// <summary>
        /// 递归获取树形结构数据
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <returns></returns>
        private List<InventoryModelDto> GetInventoryModels(List<OrderDto> orderDtos)
        {
            List<InventoryModelDto> datas = new List<InventoryModelDto>();
            foreach (OrderDto orderDto in orderDtos)
            {
                var model = GetMaterialTree(orderDto.OrderProductNumber, "", 0);

                Calculate(model, orderDto.OrderQuantity.Value, out decimal minCount, out decimal addPurQuantity, out decimal totalPrice, out decimal addPurCost, out decimal totalDemand);

                datas.Add(model);
            }

            return datas;
        }

        /// <summary>
        /// 递归查父子物料
        /// </summary>
        /// <param name="material1"></param>
        /// <param name="material2"></param>
        /// <param name="treeIndex"></param>
        /// <returns></returns>
        private InventoryModelDto GetMaterialTree(string material1, string material2, int treeIndex)
        {
            //父级
            var parent = Context.Queryable<T_ENG_BOM>()
                .LeftJoin<T_BD_MATERIAL>((a, b) => a.Fmaterialid == b.Fmaterialid)
                .LeftJoin<T_BD_MATERIAL_L>((a, b, c) => a.Fmaterialid == c.Fmaterialid)
                .LeftJoin<T_STK_INVENTORY>((a, b, c, d) => a.Fmaterialid == d.Fmaterialid)
                .LeftJoin<T_BD_UNIT_L>((a, b, c, d, e) => d.Fstockunitid == e.Funitid)
                .LeftJoin<T_BD_STOCK_L>((a, b, c, d, e, f) => d.Fstockid == f.Fstockid)
                .LeftJoin<T_ORG_ORGANIZATIONS>((a, b, c, d, e, f, g) => d.Fstockorgid == g.Forgid)
                .LeftJoin<T_ORG_ORGANIZATIONS_L>((a, b, c, d, e, f, g, h) => g.Forgid == h.Forgid)
                .LeftJoin<T_STK_INSTOCKENTRY>((a, b, c, d, e, f, g, h, i) => a.Fmaterialid == i.Fmaterialid)
                .LeftJoin<T_STK_INSTOCK>((a, b, c, d, e, f, g, h, i, j) => i.Fid == j.Fid)
                .Where((a, b, c, d, e, f, g, h, i, j) => b.Fnumber == material1)
                .Select((a, b, c, d, e, f, g, h, i, j) => new InventoryModelDto()
                {
                    TreeIndex = treeIndex,
                    Material = b.Fnumber,
                    MaterialName = c.Fname,
                    IsDull = SqlFunc.IF(c.FRdirCxdm == "呆滞").Return("是").End("否"),
                    InventoryQty = SqlFunc.IF(string.IsNullOrEmpty(d.Fbaseqty.ToString())).Return(0)
                            .End(d.Fbaseqty),
                    Menge = 1,
                    UnitPrice = 0,
                    Unit = e.Fname,
                    Warehouse = f.Fname,
                    Organization = h.Fname,
                    EntryTime = j.Fdate.ToString("yyyy-MM-dd")
                })
                .First();

            if (parent == null)
            {
                int bomId = Context.Queryable<T_ENG_BOM>()
                    .LeftJoin<T_BD_MATERIAL>((a, b) => a.Fmaterialid == b.Fmaterialid)
                    .Where((a, b) => b.Fnumber == material2)
                    .Select((a, b) => a.Fid)
                    .First();

                parent = Context.Queryable<T_ENG_BOMCHILD>()
                    .LeftJoin<T_BD_MATERIAL>((a, b) => a.Fmaterialid == b.Fmaterialid)
                    .LeftJoin<T_BD_MATERIAL_L>((a, b, c) => a.Fmaterialid == c.Fmaterialid)
                    .LeftJoin<T_STK_INVENTORY>((a, b, c, d) => a.Fmaterialid == d.Fmaterialid)
                    .LeftJoin<T_BD_UNIT_L>((a, b, c, d, e) => d.Fstockunitid == e.Funitid)
                    .LeftJoin<T_BD_STOCK_L>((a, b, c, d, e, f) => d.Fstockid == f.Fstockid)
                    .LeftJoin<T_ORG_ORGANIZATIONS>((a, b, c, d, e, f, g) => d.Fstockorgid == g.Forgid)
                    .LeftJoin<T_ORG_ORGANIZATIONS_L>((a, b, c, d, e, f, g, h) => g.Forgid == h.Forgid)
                    .LeftJoin<T_PUR_PRICELISTENTRY>((a, b, c, d, e, f, g, h, i) => b.Fmaterialid == i.Fmaterialid)
                    .LeftJoin<T_STK_INSTOCKENTRY>((a, b, c, d, e, f, g, h, i, j) => a.Fmaterialid == j.Fmaterialid)
                    .LeftJoin<T_STK_INSTOCK>((a, b, c, d, e, f, g, h, i, j, k) => j.Fid == k.Fid)
                    .LeftJoin<T_PUR_PRICELIST>((a, b, c, d, e, f, g, h, i, j, k, l) => i.Fid == l.Fid)
                    .Where((a, b, c, d, e, f, g, h, i, j, k, l) => b.Fnumber == material1 && a.Fid == bomId)
                    .OrderBy((a, b, c, d, e, f, g, h, i, j, k, l) => l.Fapprovedate, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, i, j, k, l) => new InventoryModelDto()
                    {
                        TreeIndex = treeIndex,
                        Material = b.Fnumber,
                        MaterialName = c.Fname,
                        IsDull = SqlFunc.IF(c.FRdirCxdm == "呆滞").Return("是").End("否"),
                        InventoryQty = SqlFunc.IF(string.IsNullOrEmpty(d.Fbaseqty.ToString())).Return(0)
                            .End(d.Fbaseqty),
                        Menge = a.Fnumerator / a.Fdenominator,
                        UnitPrice = SqlFunc.IF(string.IsNullOrEmpty(i.Fprice.ToString())).Return(0)
                            .End(i.Fprice),
                        Unit = e.Fname,
                        Warehouse = f.Fname,
                        Organization = h.Fname,
                        EntryTime = k.Fdate.ToString("yyyy-MM-dd")
                    })
                    .First();
            }

            //父级的所有子集
            var childMaterialList = Context.Queryable<T_ENG_BOM>()
                .LeftJoin<T_ENG_BOMCHILD>((a, b) => a.Fid == b.Fid)
                .LeftJoin<T_BD_MATERIAL>((a, b, c) => a.Fmaterialid == c.Fmaterialid)
                .LeftJoin<T_BD_MATERIAL>((a, b, c, d) => b.Fmaterialid == d.Fmaterialid)
                .Where((a, b, c, d) => c.Fnumber == material1)
                .OrderBy((a, b, c, d) => d.Fnumber)
                .Select((a, b, c, d) => d.Fnumber)
                .ToList();

            treeIndex++;
            List<InventoryModelDto> childDatas = new List<InventoryModelDto>();
            foreach (string childMaterial in childMaterialList)
            {
                var child = GetMaterialTree(childMaterial, material1, treeIndex);
                childDatas.Add(child);
            }

            if (parent != null && childDatas != null && childDatas.Count() > 0)
            {
                parent.Children = childDatas;
            }

            return parent;
        }

        /// <summary>
        /// 递归计算库存和价格
        /// </summary>
        /// <param name="data"></param>
        /// <param name="orderQuantity"></param>
        /// <param name="minCount"></param>
        /// <param name="addPurQuantity"></param>
        /// <param name="totalPrice"></param>
        /// <param name="addPurCost"></param>
        /// <param name="totalDemand"></param>
        private void Calculate(InventoryModelDto data, decimal orderQuantity, out decimal minCount, out decimal addPurQuantity, out decimal totalPrice, out decimal addPurCost, out decimal totalDemand)
        {
            minCount = 0;
            addPurQuantity = 0;
            totalPrice = 0;
            addPurCost = 0;
            totalDemand = 0;

            if (data == null)
            {
                return;
            }

            if (data.Children != null)
            {
                foreach (var child in data.Children)
                {
                    Calculate(child, orderQuantity, out decimal minCountChild, out decimal addPurQuantityChild, out decimal totalPriceChild, out decimal addPurCostChild, out decimal totalDemandChild);
                    child.TotalDemand = totalDemandChild;
                    //child.InventoryQty = minCountChild;
                    child.AdditionalPurchaseQuantity = addPurQuantityChild;
                    child.UnitPrice = totalPriceChild;
                    child.AdditionalPurchaseCost = addPurCostChild;
                }
            }

            //总需求量
            totalDemand = orderQuantity * data.Menge.Value;

            //原材料/半成品组成半成品/成品的最小生产数
            //minCount = (data.Children == null || data.Children.Count() <= 0) ? (data.InventoryQty ?? 0) : data.Children.Select(d => Math.Floor((d.InventoryQty ?? 0) / (d.Menge ?? 1))).Min();

            //额外采购数量
            //addPurQuantity = orderQuantity * data.Menge.Value - data.InventoryQty.Value;
            addPurQuantity = (data.Children == null || data.Children.Count() <= 0) ? orderQuantity * data.Menge.Value - data.InventoryQty.Value : 0;
            addPurQuantity = addPurQuantity <= 0 ? 0 : addPurQuantity;

            //半成品/成品价格
            totalPrice = (data.Children == null || data.Children.Count() <= 0) ? (data.UnitPrice ?? 0) : data.Children.Select(d => d.UnitPrice ?? 0).Sum();

            //额外采购费用
            addPurCost = addPurQuantity * totalPrice;

            if (data.TreeIndex == 0)
            {
                data.TotalDemand = orderQuantity * data.Menge;
                //data.InventoryQty = minCount;
                //data.AdditionalPurchaseQuantity = orderQuantity * data.Menge - minCount;
                data.AdditionalPurchaseQuantity = 0;
                data.UnitPrice = totalPrice;
                data.AdditionalPurchaseCost = addPurCost;
            }
        }

        /// <summary>
        /// 导出到excel
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <returns></returns>
        public List<InventoryModelDto> ExportToExcelHaveBom(List<OrderDto> orderDtos)
        {
            List<InventoryModelDto> datas = GetInventoryModels(orderDtos);

            List<InventoryModelDto> excelData = new List<InventoryModelDto>();

            // 开始遍历树形结构  
            foreach (var data in datas)
            {
                TraverseTreeHaveBom(data, excelData);
            }

            return excelData;
        }

        /// <summary>
        /// 解析树形结构数据
        /// </summary>
        /// <param name="node"></param>
        /// <param name="excelData"></param>
        private void TraverseTreeHaveBom(InventoryModelDto node, List<InventoryModelDto> excelData)
        {
            // 添加当前节点的数据到当前行
            InventoryModelDto currentRow = new InventoryModelDto();
            currentRow.TreeIndex = node.TreeIndex;
            currentRow.Material = node.Material;
            currentRow.MaterialName = node.MaterialName;
            currentRow.IsDull = node.IsDull;
            currentRow.TotalDemand = node.TotalDemand;
            currentRow.InventoryQty = node.InventoryQty;
            currentRow.Menge = node.Menge;
            currentRow.UnitPrice = node.UnitPrice;
            currentRow.Unit = node.Unit;
            currentRow.Warehouse = node.Warehouse;
            currentRow.Organization = node.Organization;
            currentRow.EntryTime = node.EntryTime;
            currentRow.AdditionalPurchaseQuantity = node.AdditionalPurchaseQuantity;
            currentRow.AdditionalPurchaseCost = node.AdditionalPurchaseCost;

            // 将当前行的数据添加到excelData中，并准备下一行的数据  
            excelData.Add(currentRow);

            // 遍历子节点
            if (node.Children != null)
            {
                foreach (var child in node.Children)
                {
                    TraverseTreeHaveBom(child, excelData);
                }
            }
        }

        /// <summary>
        /// 有BOM查询后插入库存模型记录表
        /// </summary>
        /// <param name="datas"></param>
        private void InsertRecordHaveBom(List<InventoryModelDto> datas)
        {
            List<T_RCD_INVENTORYMODEL> excelData = new List<T_RCD_INVENTORYMODEL>();

            // 开始遍历树形结构  
            foreach (var data in datas)
            {
                string groupId = Guid.NewGuid().ToString("N");
                GetRecordHaveBom(data, excelData, groupId);
            }

            int num = Context.Insertable<T_RCD_INVENTORYMODEL>(excelData).ExecuteCommand();
        }

        /// <summary>
        /// 有BOM查询后递归获取记录
        /// </summary>
        /// <param name="node"></param>
        /// <param name="excelData"></param>
        /// <param name="groupId"></param>
        private void GetRecordHaveBom(InventoryModelDto node, List<T_RCD_INVENTORYMODEL> excelData, string groupId)
        {
            T_RCD_INVENTORYMODEL currentRow = new T_RCD_INVENTORYMODEL();
            currentRow.Id = Guid.NewGuid().ToString("N");
            currentRow.GroupID = groupId;
            currentRow.TreeIndex = node.TreeIndex;
            currentRow.Material = node.Material;
            currentRow.MaterialName = node.MaterialName;
            currentRow.IsDull = node.IsDull;
            currentRow.TotalDemand = node.TotalDemand;
            currentRow.InventoryQty = node.InventoryQty;
            currentRow.Menge = node.Menge;
            currentRow.UnitPrice = node.UnitPrice;
            currentRow.Unit = node.Unit;
            currentRow.Warehouse = node.Warehouse;
            currentRow.Organization = node.Organization;
            currentRow.EntryTime = node.EntryTime;
            currentRow.AdditionalPurchaseQuantity = node.AdditionalPurchaseQuantity;
            currentRow.AdditionalPurchaseCost = node.AdditionalPurchaseCost;
            currentRow.CreateUser = App.UserName;
            currentRow.CreateTime = DateTime.Now;

            excelData.Add(currentRow);

            // 遍历子节点
            if (node.Children != null)
            {
                foreach (var child in node.Children)
                {
                    GetRecordHaveBom(child, excelData, groupId);
                }
            }
        }
    }
}

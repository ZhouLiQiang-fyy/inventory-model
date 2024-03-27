using Infrastructure;
using Infrastructure.Attribute;
using Newtonsoft.Json.Linq;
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
        public PagedInfo<InventoryModelHaveBomDto> GetInventoryModelHaveBomList(List<OrderDto> orderDtos, PagerInfo pagerInfo)
        {
            List<InventoryModelHaveBomDto> datas = GetInventoryModels(orderDtos);

            InsertRecordHaveBom(datas);

            return datas.ListToPage(pagerInfo);
        }

        /// <summary>
        /// 递归获取树形结构数据
        /// </summary>
        /// <param name="orderDtos"></param>
        /// <returns></returns>
        private List<InventoryModelHaveBomDto> GetInventoryModels(List<OrderDto> orderDtos)
        {
            List<InventoryModelHaveBomDto> datas = new List<InventoryModelHaveBomDto>();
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
        private InventoryModelHaveBomDto GetMaterialTree(string material1, string material2, int treeIndex)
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
                .Select((a, b, c, d, e, f, g, h, i, j) => new InventoryModelHaveBomDto()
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
                    .Select((a, b, c, d, e, f, g, h, i, j, k, l) => new InventoryModelHaveBomDto()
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
            List<InventoryModelHaveBomDto> childDatas = new List<InventoryModelHaveBomDto>();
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
        private void Calculate(InventoryModelHaveBomDto data, decimal orderQuantity, out decimal minCount, out decimal addPurQuantity, out decimal totalPrice, out decimal addPurCost, out decimal totalDemand)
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
        public List<InventoryModelHaveBomDto> ExportToExcelHaveBom(List<OrderDto> orderDtos)
        {
            List<InventoryModelHaveBomDto> datas = GetInventoryModels(orderDtos);

            List<InventoryModelHaveBomDto> excelData = new List<InventoryModelHaveBomDto>();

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
        private void TraverseTreeHaveBom(InventoryModelHaveBomDto node, List<InventoryModelHaveBomDto> excelData)
        {
            // 添加当前节点的数据到当前行
            InventoryModelHaveBomDto currentRow = new InventoryModelHaveBomDto();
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
        private void InsertRecordHaveBom(List<InventoryModelHaveBomDto> datas)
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
        private void GetRecordHaveBom(InventoryModelHaveBomDto node, List<T_RCD_INVENTORYMODEL> excelData, string groupId)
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

        /// <summary>
        /// 获取无BOM查询下拉数据源
        /// </summary>
        /// <returns></returns>
        public object GetDropDownListNotHaveBom()
        {
            //物料分组
            var materialGroupList = Context.Queryable<T_BD_MATERIALGROUP_L>()
                .Select(d => new
                {
                    value = d.Fid,
                    label = d.Fname
                })
                .ToList();

            //物料属性
            var materialAttributeList = Context.Queryable<T_META_FORMENUM>()
                .LeftJoin<T_META_FORMENUM_L>((a, b) => a.Fid == b.Fid)
                .LeftJoin<T_META_FORMENUMITEM>((a, b, c) => a.Fid == c.Fid)
                .LeftJoin<T_META_FORMENUMITEM_L>((a, b, c, d) => c.Fenumid == d.Fenumid)
                .Where((a, b, c, d) => b.Fname == "BD_物料属性")
                .OrderBy((a, b, c, d) => c.Fseq, OrderByType.Asc)
                .Select((a, b, c, d) => new
                {
                    value = c.Fvalue,
                    label = d.Fcaption
                })
                .ToList();

            //存货类别
            var inventoryCategoryList = Context.Queryable<T_BD_MATERIALCATEGORY_L>()
                .Select(d => new
                {
                    value = d.Fcategoryid,
                    label = d.Fname
                })
                .ToList();

            var data = new
            {
                MaterialGroups = materialGroupList,
                MaterialAttributes = materialAttributeList,
                InventoryCategories = inventoryCategoryList
            };

            return data;
        }

        /// <summary>
        /// 查询无BOM库存模型
        /// </summary>
        /// <param name="dtos"></param>
        /// <param name="pagerInfo"></param>
        /// <returns></returns>
        public PagedInfo<InventoryModelNotHaveBomDto> GetNotHaveBomInventoryModelList(List<NotHaveBomDto> dtos, PagerInfo pagerInfo)
        {
            List<InventoryModelNotHaveBomDto> datas = new List<InventoryModelNotHaveBomDto>();
            foreach (NotHaveBomDto dto in dtos)
            {
                var data = QueryNotHaveBomInventoryModelList(dto);
                datas = datas.Concat(data).ToList();
            }
            
            return datas.ListToPage(pagerInfo);
        }

        /// <summary>
        /// 单条件查询无BOM库存模型
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private List<InventoryModelNotHaveBomDto> QueryNotHaveBomInventoryModelList(NotHaveBomDto dto)
        {
            var query1 = Context.Queryable<T_BD_MATERIAL>()
                .LeftJoin<T_BD_MATERIAL_L>((a, b) => a.Fmaterialid == b.Fmaterialid)
                .LeftJoin<T_BD_MATERIALBASE>((a, b, c) => a.Fmaterialid == c.Fmaterialid)
                .LeftJoin<T_STK_INVENTORY>((a, b, c, d) => a.Fmaterialid == d.Fmaterialid)
                .LeftJoin<T_ORG_ORGANIZATIONS>((a, b, c, d, e) => d.Fstockorgid == e.Forgid)
                .LeftJoin<T_ORG_ORGANIZATIONS_L>((a, b, c, d, e, f) => e.Forgid == f.Forgid)
                .LeftJoin<T_BD_STOCK_L>((a, b, c, d, e, f, g) => d.Fstockid == g.Fstockid)
                .LeftJoin<T_BD_UNIT_L>((a, b, c, d, e, f, g, h) => d.Fstockunitid == h.Funitid)
                .LeftJoin<T_BD_MATERIALGROUP_L>((a, b, c, d, e, f, g, h, i) => a.Fmaterialgroup == i.Fid)
                .LeftJoin<T_BD_MATERIALCATEGORY_L>((a, b, c, d, e, f, g, h, i, j) => c.Fcategoryid == j.Fcategoryid)
                //.LeftJoin<T_STK_INSTOCKENTRY>((a, b, c, d, e, f, g, h, i, j, l) => a.Fmaterialid == l.Fmaterialid)
                //.LeftJoin<T_STK_INSTOCK>((a, b, c, d, e, f, g, h, i, j, l, m) => l.Fid == m.Fid)
                .WhereIF(dto.MaterialGroup.HasValue, (a, b, c, d, e, f, g, h, i, j) => a.Fmaterialgroup == dto.MaterialGroup)
                .WhereIF(!string.IsNullOrEmpty(dto.MaterialModel), (a, b, c, d, e, f, g, h, i, j) => b.Fname.Contains(dto.MaterialModel) || b.Fspecification.Contains(dto.MaterialModel))
                .WhereIF(!string.IsNullOrEmpty(dto.MaterialAttribute), (a, b, c, d, e, f, g, h, i, j) => c.Ferpclsid == dto.MaterialAttribute)
                .WhereIF(dto.InventoryCategory.HasValue, (a, b, c, d, e, f, g, h, i, j) => c.Fcategoryid == dto.InventoryCategory.Value)
                .Where((a, b, c, d, e, f, g, h, i, j) => !string.IsNullOrEmpty(f.Fname))
                .Select((a, b, c, d, e, f, g, h, i, j) => new InventoryModelNotHaveBomDto
                {
                    Organization = f.Fname,
                    Warehouse = g.Fname,
                    MaterialGroup = i.Fname,
                    Material = a.Fnumber,
                    MaterialName = b.Fname,
                    SpecificationAndModel = b.Fspecification,
                    IsDull = SqlFunc.IF(b.FRdirCxdm == "呆滞").Return("是").End("否"),
                    MaterialAttribute = c.Ferpclsid,
                    InventoryCategory = j.Fname,
                    InventoryQty = SqlFunc.IF(string.IsNullOrEmpty(d.Fbaseqty.ToString())).Return(0)
                            .End(d.Fbaseqty),
                    Unit = h.Fname,
                    //EntryTime = m.Fdate.ToString("yyyy-MM-dd")
                });

            var query2 = Context.Queryable<T_META_FORMENUM>()
                .LeftJoin<T_META_FORMENUM_L>((a, b) => a.Fid == b.Fid)
                .LeftJoin<T_META_FORMENUMITEM>((a, b, c) => a.Fid == c.Fid)
                .LeftJoin<T_META_FORMENUMITEM_L>((a, b, c, d) => c.Fenumid == d.Fenumid)
                .Where((a, b, c, d) => b.Fname == "BD_物料属性")
                .Select((a, b, c, d) => new
                {
                    c.Fvalue,
                    d.Fcaption
                });

            var data = query1.LeftJoin(query2, (x, y) => x.MaterialAttribute == y.Fvalue)
                .OrderBy((x, y) => x.Material, OrderByType.Asc)
                .Select((x, y) => new InventoryModelNotHaveBomDto
                {
                    Organization = x.Organization,
                    Warehouse = x.Warehouse,
                    MaterialGroup = x.MaterialGroup,
                    Material = x.Material,
                    MaterialName = x.MaterialName,
                    SpecificationAndModel = x.SpecificationAndModel,
                    IsDull = x.IsDull,
                    MaterialAttribute = y.Fcaption,
                    InventoryCategory = x.InventoryCategory,
                    InventoryQty = x.InventoryQty,
                    Unit = x.Unit
                })
                .ToList();

            return data;
        }

        /// <summary>
        /// 导出无BOM库存模型
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        public List<InventoryModelNotHaveBomDto> ExportToExcelNotHaveBom(List<NotHaveBomDto> dtos)
        {
            List<InventoryModelNotHaveBomDto> datas = new List<InventoryModelNotHaveBomDto>();
            foreach (NotHaveBomDto dto in dtos)
            {
                var data = QueryNotHaveBomInventoryModelList(dto);
                datas = datas.Concat(data).ToList();
            }

            return datas;
        }
    }
}

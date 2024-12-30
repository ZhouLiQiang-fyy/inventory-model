using SqlSugar.IOC;
using ZR.Model.Models;
using ZR.Model.System;
using ZR.Model.System.Generate;
using ZR.ServiceCore.Inventory.Models;
using ZR.ServiceCore.Model;

namespace ZR.ServiceCore.SqlSugar
{
    /// <summary>
    /// 初始化表
    /// </summary>
    public class InitTable
    {
        /// <summary>
        /// 创建db、表
        /// </summary>
        public static void InitDb()
        {
            StaticConfig.CodeFirst_MySqlTableEngine = " InnoDB ";

            var db = DbScoped.SugarScope;
            //建库：如果不存在创建数据库存在不会重复创建 
            db.DbMaintenance.CreateDatabase();// 注意 ：Oracle和个别国产库需不支持该方法，需要手动建库 

            //var baseType = typeof(SysBase);
            //var entityes = AssemblyUtils.GetAllTypes().Where(p => !p.IsAbstract && p != baseType && p.GetCustomAttribute<SugarTable>() != null).ToArray();
            //db.CodeFirst.InitTables(entityes);

            //27个表,建议先使用下面方法初始化表，方便排查问题
            db.CodeFirst.InitTables(typeof(SysUser));
            db.CodeFirst.InitTables(typeof(SysRole));
            db.CodeFirst.InitTables(typeof(SysDept));
            db.CodeFirst.InitTables(typeof(SysPost));
            db.CodeFirst.InitTables(typeof(SysFile));
            db.CodeFirst.InitTables(typeof(SysConfig));
            db.CodeFirst.InitTables(typeof(SysNotice));
            db.CodeFirst.InitTables(typeof(SysLogininfor));
            db.CodeFirst.InitTables(typeof(SysOperLog));
            db.CodeFirst.InitTables(typeof(SysMenu));
            db.CodeFirst.InitTables(typeof(SysRoleMenu));
            db.CodeFirst.InitTables(typeof(SysRoleDept));
            db.CodeFirst.InitTables(typeof(SysUserRole));
            db.CodeFirst.InitTables(typeof(SysUserPost));
            db.CodeFirst.InitTables(typeof(SysTasks));
            db.CodeFirst.InitTables(typeof(SysTasksLog));
            db.CodeFirst.InitTables(typeof(CommonLang));
            db.CodeFirst.InitTables(typeof(GenTable));
            db.CodeFirst.InitTables(typeof(GenTableColumn));
            db.CodeFirst.InitTables(typeof(Article));
            db.CodeFirst.InitTables(typeof(ArticleCategory));
            db.CodeFirst.InitTables(typeof(SysDictData));
            db.CodeFirst.InitTables(typeof(SysDictType));
            db.CodeFirst.InitTables(typeof(SqlDiffLog));
            db.CodeFirst.InitTables(typeof(EmailTpl));
            db.CodeFirst.InitTables(typeof(SmsCodeLog));
            db.CodeFirst.InitTables(typeof(EmailLog));

            db.CodeFirst.InitTables(typeof(T_BD_MATERIAL));
            db.CodeFirst.InitTables(typeof(T_BD_MATERIAL_L));
            db.CodeFirst.InitTables(typeof(T_BD_MATERIALBASE));
            db.CodeFirst.InitTables(typeof(T_BD_MATERIALCATEGORY));
            db.CodeFirst.InitTables(typeof(T_BD_MATERIALCATEGORY_L));
            db.CodeFirst.InitTables(typeof(T_BD_MATERIALGROUP));
            db.CodeFirst.InitTables(typeof(T_BD_MATERIALGROUP_L));
            db.CodeFirst.InitTables(typeof(T_BD_STOCK));
            db.CodeFirst.InitTables(typeof(T_BD_STOCK_L));
            db.CodeFirst.InitTables(typeof(T_BD_STOCKSTATUS));
            db.CodeFirst.InitTables(typeof(T_BD_STOCKSTATUS_L));
            db.CodeFirst.InitTables(typeof(T_BD_UNIT));
            db.CodeFirst.InitTables(typeof(T_BD_UNIT_L));
            db.CodeFirst.InitTables(typeof(T_ENG_BOM));
            db.CodeFirst.InitTables(typeof(T_ENG_BOMCHILD));
            db.CodeFirst.InitTables(typeof(T_META_FORMENUM));
            db.CodeFirst.InitTables(typeof(T_META_FORMENUM_L));
            db.CodeFirst.InitTables(typeof(T_META_FORMENUMITEM));
            db.CodeFirst.InitTables(typeof(T_META_FORMENUMITEM_L));
            db.CodeFirst.InitTables(typeof(T_ORG_ORGANIZATIONS));
            db.CodeFirst.InitTables(typeof(T_ORG_ORGANIZATIONS_L));
            db.CodeFirst.InitTables(typeof(T_PUR_PRICELIST));
            db.CodeFirst.InitTables(typeof(T_PUR_PRICELISTENTRY));
            db.CodeFirst.InitTables(typeof(T_RCD_INVENTORYMODEL));
            db.CodeFirst.InitTables(typeof(T_STK_INSTOCK));
            db.CodeFirst.InitTables(typeof(T_STK_INSTOCKENTRY));
            db.CodeFirst.InitTables(typeof(T_STK_INVENTORY));
        }
    }
}

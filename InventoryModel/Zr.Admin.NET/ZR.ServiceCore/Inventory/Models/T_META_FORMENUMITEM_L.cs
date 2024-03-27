using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 枚举值中文描述类
    ///</summary>
    [SugarTable("T_META_FORMENUMITEM_L")]
    [Tenant("0")]
    public class T_META_FORMENUMITEM_L
    {
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPKID", IsPrimaryKey = true)]
        public string Fpkid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FENUMID")]
        public string Fenumid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FLOCALEID")]
        public int? Flocaleid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FCAPTION")]
        public string Fcaption { get; set; }
    }
}

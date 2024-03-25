using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 仓库描述表
    ///</summary>
    [SugarTable("T_BD_STOCK_L")]
    [Tenant("0")]
    public class T_BD_STOCK_L
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPKID", IsPrimaryKey = true)]
        public int Fpkid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKID")]
        public int Fstockid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FLOCALEID")]
        public int Flocaleid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FNAME")]
        public string Fname { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FDESCRIPTION")]
        public string Fdescription { get; set; }
    }
}

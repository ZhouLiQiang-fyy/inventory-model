using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 枚举值类
    ///</summary>
    [SugarTable("T_META_FORMENUMITEM")]
    [Tenant("0")]
    public class T_META_FORMENUMITEM
    {
        /// <summary>
        ///  
        /// 默认值: (newid())
        ///</summary>
        [SugarColumn(ColumnName = "FID")]
        public string Fid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FENUMID", IsPrimaryKey = true)]
        public string Fenumid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FVALUE")]
        public string Fvalue { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSEQ")]
        public int Fseq { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FINVALID")]
        public string Finvalid { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 枚举类别类
    ///</summary>
    [SugarTable("T_META_FORMENUM")]
    [Tenant("0")]
    public class T_META_FORMENUM
    {
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FID", IsPrimaryKey = true)]
        public string Fid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCATEGORY")]
        public int Fcategory { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FISSYSPRESET")]
        public string Fissyspreset { get; set; }
    }
}

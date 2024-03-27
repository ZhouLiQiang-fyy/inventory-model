using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 物料存货类别类
    ///</summary>
    [SugarTable("T_BD_MATERIALCATEGORY")]
    [Tenant("0")]
    public class T_BD_MATERIALCATEGORY
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCATEGORYID", IsPrimaryKey = true)]
        public int Fcategoryid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FNUMBER")]
        public string Fnumber { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMASTERID")]
        public int? Fmasterid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCREATEORGID")]
        public int Fcreateorgid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FUSEORGID")]
        public int Fuseorgid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCREATORID")]
        public int Fcreatorid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (getdate())
        ///</summary>
        [SugarColumn(ColumnName = "FCREATEDATE")]
        public DateTime Fcreatedate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFIERID")]
        public int Fmodifierid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (getdate())
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFYDATE")]
        public DateTime Fmodifydate { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FDOCUMENTSTATUS")]
        public string Fdocumentstatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FFORBIDSTATUS")]
        public string Fforbidstatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAPPROVERID")]
        public int? Fapproverid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FAPPROVEDATE")]
        public DateTime? Fapprovedate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FFORBIDDERID")]
        public int? Fforbidderid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FFORBIDDATE")]
        public DateTime? Fforbiddate { get; set; }
    }
}

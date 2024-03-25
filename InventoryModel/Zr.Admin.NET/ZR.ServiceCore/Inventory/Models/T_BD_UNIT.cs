using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 单位编码表
    ///</summary>
    [SugarTable("T_BD_UNIT")]
    [Tenant("0")]
    public class T_BD_UNIT
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FUNITID", IsPrimaryKey = true)]
        public int Funitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMASTERID")]
        public int Fmasterid { get; set; }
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
        ///</summary>
        [SugarColumn(ColumnName = "FCREATEDATE")]
        public DateTime? Fcreatedate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFIERID")]
        public int Fmodifierid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFYDATE")]
        public DateTime? Fmodifydate { get; set; }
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
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FNUMBER")]
        public string Fnumber { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FUNITGROUPID")]
        public int Funitgroupid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISBASEUNIT")]
        public string Fisbaseunit { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISSYSTEMSET")]
        public string Fissystemset { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPRECISION")]
        public int Fprecision { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FROUNDTYPE")]
        public string Froundtype { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// BOM表
    ///</summary>
    [SugarTable("T_ENG_BOM")]
    [Tenant("0")]
    public class T_ENG_BOM
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FID", IsPrimaryKey = true)]
        public int Fid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMASTERID")]
        public int? Fmasterid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FNUMBER")]
        public string Fnumber { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FBILLTYPE")]
        public string Fbilltype { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FDOCUMENTSTATUS")]
        public string Fdocumentstatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBOMUSE")]
        public int Fbomuse { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBOMCATEGORY")]
        public int Fbomcategory { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMATERIALID")]
        public int? Fmaterialid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FUNITID")]
        public int? Funitid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FYIELDRATE")]
        public decimal? Fyieldrate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISDEFAULT")]
        public string Fisdefault { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FAUTHGROUPID")]
        public int? Fauthgroupid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FFORBIDSTATUS")]
        public string Fforbidstatus { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FCREATEORGID")]
        public int? Fcreateorgid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FUSEORGID")]
        public int? Fuseorgid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FCREATORID")]
        public int? Fcreatorid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FCREATEDATE")]
        public DateTime? Fcreatedate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFIERID")]
        public int? Fmodifierid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFYDATE")]
        public DateTime? Fmodifydate { get; set; }
        /// <summary>
        ///  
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
        ///</summary>
        [SugarColumn(ColumnName = "FBASEUNITID")]
        public int? Fbaseunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((1))
        ///</summary>
        [SugarColumn(ColumnName = "FQTY")]
        public decimal Fqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((1))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEQTY")]
        public decimal Fbaseqty { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FCFGBOMID")]
        public int? Fcfgbomid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FGROUP")]
        public int? Fgroup { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FPLMBOMID")]
        public string Fplmbomid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('B')
        ///</summary>
        [SugarColumn(ColumnName = "FBOMSRC")]
        public string Fbomsrc { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAUXPROPID")]
        public int Fauxpropid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMDLID")]
        public int Fmdlid { get; set; }
    }
}

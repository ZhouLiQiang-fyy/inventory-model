using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// BOM子表
    ///</summary>
    [SugarTable("T_ENG_BOMCHILD")]
    [Tenant("0")]
    public class T_ENG_BOMCHILD
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FID")]
        public int Fid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FENTRYID", IsPrimaryKey = true)]
        public int Fentryid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FSEQ")]
        public int? Fseq { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMATERIALID")]
        public int? Fmaterialid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FMATERIALTYPE")]
        public string Fmaterialtype { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FUNITID")]
        public int? Funitid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FDOSAGETYPE")]
        public string Fdosagetype { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((10))
        ///</summary>
        [SugarColumn(ColumnName = "FOPERID")]
        public int? Foperid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FPROCESSID")]
        public int? Fprocessid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((1))
        ///</summary>
        [SugarColumn(ColumnName = "FNUMERATOR")]
        public decimal Fnumerator { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((1))
        ///</summary>
        [SugarColumn(ColumnName = "FDENOMINATOR")]
        public decimal Fdenominator { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FFIXSCRAPQTY")]
        public decimal Ffixscrapqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSCRAPRATE")]
        public decimal Fscraprate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDISASSMBLERATE")]
        public decimal Fdisassmblerate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FEFFECTDATE")]
        public DateTime? Feffectdate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FEXPIREDATE")]
        public DateTime? Fexpiredate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FISSUETYPE")]
        public string Fissuetype { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FBACKFLUSHTYPE")]
        public string Fbackflushtype { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FSUPPLYORG")]
        public int? Fsupplyorg { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKID")]
        public int? Fstockid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKLOCID")]
        public int? Fstocklocid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISGETSCRAP")]
        public string Fisgetscrap { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FALLOWOVER")]
        public string Fallowover { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FOVERRATE")]
        public decimal Foverrate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FOWNERTYPEID")]
        public string Fownertypeid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FOWNERID")]
        public int? Fownerid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FTIMEUNIT")]
        public int? Ftimeunit { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FOFFSETTIME")]
        public decimal Foffsettime { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISKEYCOMPONENT")]
        public string Fiskeycomponent { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAUXPROPID")]
        public int? Fauxpropid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FPOSITIONNO")]
        public string Fpositionno { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FBOMID")]
        public int? Fbomid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (newid())
        ///</summary>
        [SugarColumn(ColumnName = "FGUID")]
        public string Fguid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FBASEUNITID")]
        public int? Fbaseunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASENUMERATOR")]
        public decimal Fbasenumerator { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEDENOMINATOR")]
        public decimal Fbasedenominator { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEFIXSCRAPQTY")]
        public decimal Fbasefixscrapqty { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FENTRYROWID")]
        public string Fentryrowid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FREPLACEGROUP")]
        public int Freplacegroup { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FQTY")]
        public decimal? Fqty { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FACTUALQTY")]
        public decimal? Factualqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('2')
        ///</summary>
        [SugarColumn(ColumnName = "FOVERCONTROLMODE")]
        public string Fovercontrolmode { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCHILDSUPPLYORGID")]
        public int? Fchildsupplyorgid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FOPTQUEUE")]
        public string Foptqueue { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMASTERID")]
        public int Fmasterid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISMINISSUEQTY")]
        public string Fisminissueqty { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FRECORDDATA")]
        public string Frecorddata { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FSUPPLYTYPE")]
        public string Fsupplytype { get; set; }
    }
}

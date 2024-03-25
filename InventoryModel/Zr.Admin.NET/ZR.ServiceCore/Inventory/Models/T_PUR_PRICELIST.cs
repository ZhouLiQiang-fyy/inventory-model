using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 采购主表
    ///</summary>
    [SugarTable("T_PUR_PRICELIST")]
    [Tenant("0")]
    public class T_PUR_PRICELIST
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FID", IsPrimaryKey = true)]
        public int Fid { get; set; }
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
        [SugarColumn(ColumnName = "FSUPPLIERID")]
        public int Fsupplierid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSUPPLIERLOCID")]
        public int Fsupplierlocid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPRICETYPE")]
        public string Fpricetype { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPRICEOBJECT")]
        public string Fpriceobject { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISINCLUDEDTAX")]
        public string Fisincludedtax { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCURRENCYID")]
        public int Fcurrencyid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPRICER")]
        public int Fpricer { get; set; }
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
        /// 默认值: (getdate())
        ///</summary>
        [SugarColumn(ColumnName = "FEFFECTIVEDATE")]
        public DateTime Feffectivedate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('2100-01-01')
        ///</summary>
        [SugarColumn(ColumnName = "FEXPIRYDATE")]
        public DateTime Fexpirydate { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FNOTE")]
        public string Fnote { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPURCHASEORGID")]
        public int Fpurchaseorgid { get; set; }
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
        ///</summary>
        [SugarColumn(ColumnName = "FMODIFYDATE")]
        public DateTime? Fmodifydate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAPPROVERID")]
        public int Fapproverid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FAPPROVEDATE")]
        public DateTime? Fapprovedate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FFORBIDERID")]
        public int Fforbiderid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FFORBIDDATE")]
        public DateTime? Fforbiddate { get; set; }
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
        [SugarColumn(ColumnName = "FMASTERID")]
        public int Fmasterid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FDEFPRICELISTID")]
        public string Fdefpricelistid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSUPPLIERMASTERID")]
        public int Fsuppliermasterid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FISPRICEEXCLUDETAX")]
        public string Fispriceexcludetax { get; set; }
    }
}

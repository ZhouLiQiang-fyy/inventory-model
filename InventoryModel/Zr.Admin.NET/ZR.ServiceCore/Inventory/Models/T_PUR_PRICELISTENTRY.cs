using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 单价表
    ///</summary>
    [SugarTable("T_PUR_PRICELISTENTRY")]
    [Tenant("0")]
    public class T_PUR_PRICELISTENTRY
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FENTRYID", IsPrimaryKey = true)]
        public int Fentryid { get; set; }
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
        [SugarColumn(ColumnName = "FSEQ")]
        public int Fseq { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMATERIALID")]
        public int Fmaterialid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FUNITID")]
        public int Funitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMATERIALTYPEID")]
        public int Fmaterialtypeid { get; set; }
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
        [SugarColumn(ColumnName = "FTOQTY")]
        public decimal Ftoqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPRICE")]
        public decimal Fprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPRICECOEFFICIENT")]
        public decimal Fpricecoefficient { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FUPPRICE")]
        public decimal Fupprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDOWNPRICE")]
        public decimal Fdownprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: (getdate())
        ///</summary>
        [SugarColumn(ColumnName = "FEFFECTIVEDATE")]
        public DateTime Feffectivedate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FEXPIRYDATE")]
        public DateTime? Fexpirydate { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FSRCBILLNO")]
        public string Fsrcbillno { get; set; }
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
        [SugarColumn(ColumnName = "FDISABLESTATUS")]
        public string Fdisablestatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDISABLERID")]
        public int Fdisablerid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FDISABLEDATE")]
        public DateTime? Fdisabledate { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FNOTE")]
        public string Fnote { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPATIDENTITY")]
        public string Fpatidentity { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FCATALOGNO")]
        public string Fcatalogno { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCATALOGENTRYID")]
        public int Fcatalogentryid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0.0))
        ///</summary>
        [SugarColumn(ColumnName = "FTAXPRICE")]
        public decimal Ftaxprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0.0))
        ///</summary>
        [SugarColumn(ColumnName = "FTAXRATE")]
        public decimal Ftaxrate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPROCESSID")]
        public int Fprocessid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPUBLICWASTEPRICE")]
        public decimal Fpublicwasteprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FWASTEPRICE")]
        public decimal Fwasteprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPUBLICWASTETAXPRICE")]
        public decimal Fpublicwastetaxprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FWASTETAXPRICE")]
        public decimal Fwastetaxprice { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPROCESSORGID")]
        public int Fprocessorgid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMMASTERID")]
        public int Fmmasterid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('U')
        ///</summary>
        [SugarColumn(ColumnName = "FROWAUDITSTATUS")]
        public string Frowauditstatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FFROMQTY")]
        public decimal Ffromqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPRICEFROM")]
        public string Fpricefrom { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FFROMBILLNO")]
        public string Ffrombillno { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDEFBASEDATAO")]
        public int Fdefbasedatao { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDEFBASEDATAT")]
        public int Fdefbasedatat { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FDEFASSISTANTO")]
        public string Fdefassistanto { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FDEFASSISTANTT")]
        public string Fdefassistantt { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FDEFTEXTO")]
        public string Fdeftexto { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FDEFTEXTT")]
        public string Fdeftextt { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDEFAULTPRICEO")]
        public decimal Fdefaultpriceo { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDEFAULTPRICET")]
        public decimal Fdefaultpricet { get; set; }
    }
}

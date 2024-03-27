using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 物料基本信息类
    ///</summary>
    [SugarTable("T_BD_MATERIALBASE")]
    [Tenant("0")]
    public class T_BD_MATERIALBASE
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
        [SugarColumn(ColumnName = "FMATERIALID")]
        public int Fmaterialid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FERPCLSID")]
        public string Ferpclsid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCATEGORYID")]
        public int? Fcategoryid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FBASEUNITID")]
        public int? Fbaseunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISPURCHASE")]
        public string Fispurchase { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISSALE")]
        public string Fissale { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISINVENTORY")]
        public string Fisinventory { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISPRODUCE")]
        public string Fisproduce { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISSUBCONTRACT")]
        public string Fissubcontract { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISPICK")]
        public string Fispick { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISASSET")]
        public string Fisasset { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISREALTIMEACCOUT")]
        public string Fisrealtimeaccout { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FTAXTYPE")]
        public string Ftaxtype { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FTYPEID")]
        public int? Ftypeid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FTAXRATEID")]
        public int? Ftaxrateid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISVMIBUSINESS")]
        public string Fisvmibusiness { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FGROSSWEIGHT")]
        public decimal Fgrossweight { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FNETWEIGHT")]
        public decimal Fnetweight { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FWEIGHTUNITID")]
        public int Fweightunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FLENGTH")]
        public decimal Flength { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FWIDTH")]
        public decimal Fwidth { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FHEIGHT")]
        public decimal Fheight { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FVOLUME")]
        public decimal Fvolume { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FVOLUMEUNITID")]
        public int Fvolumeunitid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FBARCODE")]
        public string Fbarcode { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FCONFIGTYPE")]
        public string Fconfigtype { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FSUITE")]
        public string Fsuite { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FCOSTPRICERATE")]
        public decimal? Fcostpricerate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FNameEn")]
        public string FNameEn { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FSysModel")]
        public string FSysModel { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FColor")]
        public string FColor { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FSpreadName")]
        public string FSpreadName { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FMAKEINVOICEPARTY")]
        public string Fmakeinvoiceparty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FFEATUREITEM")]
        public string Ffeatureitem { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FUSEORGID")]
        public int Fuseorgid { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 采购入库单物料明细表
    ///</summary>
    [SugarTable("T_STK_INSTOCKENTRY")]
    [Tenant("0")]
    public class T_STK_INSTOCKENTRY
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
        [SugarColumn(ColumnName = "FAUXPROPID")]
        public int Fauxpropid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMUSTQTY")]
        public decimal Fmustqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FREALQTY")]
        public decimal Frealqty { get; set; }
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
        [SugarColumn(ColumnName = "FSTOCKLOCID")]
        public int Fstocklocid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKSTATUSID")]
        public int Fstockstatusid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FPRODUCEDATE")]
        public DateTime? Fproducedate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FEXPIRYDATE")]
        public DateTime? Fexpirydate { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FSHELFLIFE")]
        public decimal? Fshelflife { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FLOT")]
        public int Flot { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FLOT_TEXT")]
        public string FlotText { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FSUPPLIERLOT")]
        public string Fsupplierlot { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEUNITID")]
        public int Fbaseunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEUNITQTY")]
        public decimal Fbaseunitqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAUXUNITID")]
        public int Fauxunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAUXUNITQTY")]
        public decimal Fauxunitqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEJOINQTY")]
        public decimal Fbasejoinqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBOMID")]
        public int Fbomid { get; set; }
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
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FNOTE")]
        public string Fnote { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPOORDERNO")]
        public string Fpoorderno { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FCONTRACTNO")]
        public string Fcontractno { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FREQTRACENO")]
        public string Freqtraceno { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FSRCBILLTYPEID")]
        public string Fsrcbilltypeid { get; set; }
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
        [SugarColumn(ColumnName = "FSRCROWID")]
        public int Fsrcrowid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKFLAG")]
        public string Fstockflag { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FOWNERTYPEID")]
        public string Fownertypeid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FOWNERID")]
        public int Fownerid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FKEEPERTYPEID")]
        public string Fkeepertypeid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FKEEPERID")]
        public int Fkeeperid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVESTOCKSTATUS")]
        public int Freceivestockstatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVESTOCKFLAG")]
        public string Freceivestockflag { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVEOWNERTYPEID")]
        public string Freceiveownertypeid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVEOWNERID")]
        public int Freceiveownerid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEMUSTQTY")]
        public decimal Fbasemustqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVESTOCKID")]
        public int Freceivestockid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVESTOCKLOCID")]
        public int Freceivestocklocid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVELOT")]
        public int Freceivelot { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVELOT_TEXT")]
        public string FreceivelotText { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVEAUXPROPID")]
        public int Freceiveauxpropid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASEAPJOINQTY")]
        public decimal Fbaseapjoinqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRETURNJOINQTY")]
        public decimal Freturnjoinqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBASERETURNJOINQTY")]
        public decimal Fbasereturnjoinqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FBFLOWID")]
        public string Fbflowid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FMTONO")]
        public string Fmtono { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FPROJECTNO")]
        public string Fprojectno { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FGIVEAWAY")]
        public string Fgiveaway { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0.0))
        ///</summary>
        [SugarColumn(ColumnName = "FSAMPLEDAMAGEQTY")]
        public decimal Fsampledamageqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0.0))
        ///</summary>
        [SugarColumn(ColumnName = "FSAMPLEDAMAGEBASEQTY")]
        public decimal Fsampledamagebaseqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FCHECKINCOMING")]
        public string Fcheckincoming { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FEXTAUXUNITID")]
        public int Fextauxunitid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FEXTAUXUNITQTY")]
        public decimal Fextauxunitqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FRECEIVEMTONO")]
        public string Freceivemtono { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISRECEIVEUPDATESTOCK")]
        public string Fisreceiveupdatestock { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FWWINTYPE")]
        public string Fwwintype { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPOORDERENTRYID")]
        public int Fpoorderentryid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FSRCENTRYID")]
        public string Fsrcentryid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FCMKBARCODE")]
        public string Fcmkbarcode { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FAllotBaseQty")]
        public decimal FAllotBaseQty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FDeliveryName")]
        public string FDeliveryName { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FIsScanEntry")]
        public string FIsScanEntry { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FALLAMOUNTEXCEPTDISCOUNT")]
        public decimal Fallamountexceptdiscount { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "F_XMENTRY")]
        public int FXmentry { get; set; }
    }
}

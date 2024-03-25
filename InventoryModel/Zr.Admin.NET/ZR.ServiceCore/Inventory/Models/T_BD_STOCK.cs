using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 仓库编码表
    ///</summary>
    [SugarTable("T_BD_STOCK")]
    [Tenant("0")]
    public class T_BD_STOCK
    {
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKID", IsPrimaryKey = true)]
        public int Fstockid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FMASTERID")]
        public int Fmasterid { get; set; }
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
        [SugarColumn(ColumnName = "FPRINCIPAL")]
        public int Fprincipal { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FTEL")]
        public string Ftel { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FLOCATIONSCHEME")]
        public int Flocationscheme { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FALLOWATPCHECK")]
        public string Fallowatpcheck { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FALLOWMRPPLAN")]
        public string Fallowmrpplan { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISOPENLOCATION")]
        public string Fisopenlocation { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FALLOWLOCK")]
        public string Fallowlock { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FALLOWMINUSQTY")]
        public string Fallowminusqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FADDRESS")]
        public string Faddress { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FGROUP")]
        public int Fgroup { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FSYSDEFAULT")]
        public string Fsysdefault { get; set; }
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
        [SugarColumn(ColumnName = "FAUDITORID")]
        public int Fauditorid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FAUDITDATE")]
        public DateTime? Fauditdate { get; set; }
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
        [SugarColumn(ColumnName = "FLOCATIONID")]
        public int Flocationid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKPROPERTY")]
        public short Fstockproperty { get; set; }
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
        [SugarColumn(ColumnName = "FCUSTOMERID")]
        public int Fcustomerid { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "FSTOCKSTATUSTYPE")]
        public string Fstockstatustype { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDEFSTOCKSTATUSID")]
        public int Fdefstockstatusid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FDEFRECEIVESTATUSID")]
        public int Fdefreceivestatusid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FTHIRDSTOCKNO")]
        public string Fthirdstockno { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FAVAILABLEALERT")]
        public string Favailablealert { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FTHIRDSTOCKTYPE")]
        public string Fthirdstocktype { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FAVAILABLEPICKING")]
        public string Favailablepicking { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((1))
        ///</summary>
        [SugarColumn(ColumnName = "FSORTINGPRIORITY")]
        public int Fsortingpriority { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FISGYSTOCK")]
        public string Fisgystock { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FGYSTOCKNUMBER")]
        public string Fgystocknumber { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FGYSYNSTATUS")]
        public string Fgysynstatus { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPointsRate")]
        public decimal FPointsRate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FBranchID")]
        public long FBranchID { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('0')
        ///</summary>
        [SugarColumn(ColumnName = "FNOTEXPQTY")]
        public string Fnotexpqty { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('3')
        ///</summary>
        [SugarColumn(ColumnName = "FLOCLISTFORMATTER")]
        public string Floclistformatter { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models
{
    /// <summary>
    /// 物料分组类
    ///</summary>
    [SugarTable("T_BD_MATERIALGROUP")]
    [Tenant("0")]
    public class T_BD_MATERIALGROUP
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
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FGROUPID")]
        public string Fgroupid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPARENTID")]
        public long? Fparentid { get; set; }
        /// <summary>
        ///  
        /// 默认值: (' ')
        ///</summary>
        [SugarColumn(ColumnName = "FFULLPARENTID")]
        public string Ffullparentid { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FLEFT")]
        public int? Fleft { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FRIGHT")]
        public int? Fright { get; set; }
        /// <summary>
        ///  
        /// 默认值: ((0))
        ///</summary>
        [SugarColumn(ColumnName = "FPOINTRATE")]
        public decimal Fpointrate { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FShowPOS")]
        public string FShowPOS { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('1')
        ///</summary>
        [SugarColumn(ColumnName = "FShowBigScreen")]
        public string FShowBigScreen { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FPICTUREUPLOAD")]
        public string Fpictureupload { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FPICTUREURL")]
        public string Fpictureurl { get; set; }
        /// <summary>
        ///  
        /// 默认值: ('')
        ///</summary>
        [SugarColumn(ColumnName = "FONLINENAME")]
        public string Fonlinename { get; set; }
    }
}

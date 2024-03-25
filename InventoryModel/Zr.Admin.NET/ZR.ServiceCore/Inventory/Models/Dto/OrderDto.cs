using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZR.ServiceCore.Inventory.Models.Dto
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderDto
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int? Index { get; set; }
        /// <summary>
        /// 订单产品型号
        /// </summary>
        public string OrderProductNumber {  get; set; }
        /// <summary>
        /// 订单数量
        /// </summary>
        public decimal? OrderQuantity {  get; set; }
    }
}

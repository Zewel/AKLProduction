using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    public class SendToWashSizeSubDetails
    {
        
        public int? StyleId { get; set; }
        public int? PoId { get; set; }
        public int? SizeId { get; set; }
        public int? WashSizeQty { get; set; }
        public int? GoodsItemId { get; set; }

    }
}

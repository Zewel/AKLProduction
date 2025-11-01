using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    public class SendToWashDetails
    {
        
        public int StyleId { get; set; }
        public int PoId { get; set; }
        public int SendToWashQty { get; set; }
        public int NumberOfBag { get; set; }
        public int? GoodsItemId { get; set; }
    }
}

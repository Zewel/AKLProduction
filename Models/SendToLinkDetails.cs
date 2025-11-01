using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("SendToLinkDetails")]
    public class SendToLinkDetails
    {
        [Key]
        public int SendToLinkingDetailsId { get; set; }
        public int SendToLinkingMasterId { get; set; }
        public int KnnitProductionId { get; set; }
        public int StyleId { get; set; }
        public int PoId { get; set; }
        public int KnittQty { get; set; }
        public int KnittSizeId { get; set; }
    }
}

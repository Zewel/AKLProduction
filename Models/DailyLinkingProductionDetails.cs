using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("DailyLinkingProductionDetails")]
    public class DailyLinkingProductionDetails
    {
        [Key]
        public long LinkingLineProductionDetailsId { get; set; }
        public long LinkingLineProductionMasterId { get; set; }
        public int? PoId { get; set; }
        public int? SizeCode { get; set; }
        public int? LinkingQty { get; set; }
        public int? StyleId { get; set; }
        
    }
}

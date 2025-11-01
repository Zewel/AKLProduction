using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("DailyLinkingProductionMaster")]
    public class DailyLinkingProductionMaster
    {
        [Key]
        public long LinkingLineProductionMasterId { get; set; }
        public int? LinkingLineId { get; set; }
        public int? FactoryId { get; set; }
        public long? LineStyleManPowerId { get; set; }
        public int? StyleId { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? LinkingDate { get; set; }
        public int? GoodsItemId { get; set; }
        public List<DailyLinkingProductionDetails> DailyLinkingProductionDetailsList { get; set; }
    }
}

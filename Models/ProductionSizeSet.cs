using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("ProductionSizeSet")]
    public class ProductionSizeSet
    {
        [Key]
        public long SizeSetId { get; set; }
        public int PlanningSlotDetailsId { get; set; }
        public int StyleCode { get; set; }
        public int PoCode { get; set; }
        public int SizeCode { get; set; }
        public int KnittQty { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public decimal? ProductionWeightLBS { get; set; }

        public int FactoryId { get; set; }
        public int? CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}

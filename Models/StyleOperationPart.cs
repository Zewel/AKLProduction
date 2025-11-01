using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("StyleOperationPart")]
    public class StyleOperationPart
    {
        [Key]
        public int StyleOpId { get; set; }
        public int? StyleId { get; set; }
        public int? FactoryId { get; set; }
        public int? KntOperationId { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool CountOn { get; set; }

    }
}

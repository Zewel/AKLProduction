using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{

    [Table("BOMCheckStyleHistory")]
    public class BOMCheckStyleHistory
    {
        [Key]
        public long BOMCheckStyleStatusId { get; set; }
        public long BOMCheckInfoId { get; set; }
        public string BOMCheckStatus { get; set; }
        public DateTime CreateDate { get; set; }
    }
}

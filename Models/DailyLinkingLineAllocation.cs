using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("DailyLinkingLineAllocation")]
    public class DailyLinkingLineAllocation
    {
        [Key]
        public long LineStyleManPowerId { get; set; }
        public int FactoryId { get; set; }
        public long LinkingLineId { get; set; }
        public int StyleId { get; set; }
        public int PoId { get; set; }
        public DateTime LinkingDate { get; set; }
        public decimal LinkingSMV { get; set; }
        public decimal? TirmmingSMV { get; set; }
        public decimal? MendingSMV { get; set; }
        public decimal? BartackSMV { get; set; }
        public decimal? OverLockSMV { get; set; }
        public decimal? OtherSMV { get; set; }
        public decimal LinkingMan { get; set; }
        public decimal? TrimmingMan { get; set; }
        public decimal? MendingMan { get; set; }
        public decimal? BartackMan { get; set; }
        public decimal? OverlockMan { get; set; }
        public decimal? OtherMan { get; set; }
        public decimal? WorkingHour { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}

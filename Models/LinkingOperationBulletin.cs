using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("LinkingOperationBulletin")]
    public class LinkingOperationBulletin
    {
        [Key]
        public int LinkingOperationId { get; set; }
        public int StyleCode { get; set; }
        public decimal LinkingIESmv { get; set; }
        public decimal? LinkingTGTHr { get; set; }
        public decimal? LinkingMcnReq { get; set; }
        public decimal? LinkingOpReq { get; set; }
        public decimal? TrimmingIESmv { get; set; }
        public decimal? TrimmingTGTHr { get; set; }
        public decimal? TrimmingMcnReq { get; set; }
        public decimal? TrimmingOpReq { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? FactoryId { get; set; }
    }
}

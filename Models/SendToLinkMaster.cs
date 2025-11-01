using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("SendToLinkMaster")]
    public class SendToLinkMaster
    {
        [Key]
        public int SendToLinkingMasterId { get; set; }
        public int LinkingUnit { get; set; }
        public string ResponsiblePerson { get; set; }
        public string SendToLinkingCode { get; set; }
        public int? StyleId { get; set; }
        public int? PoCode { get; set; }
        public int? TotalQty { get; set; }
        public int? CreateBy { get; set; }
        public int? CompanyId { get; set; }
        public DateTime? CreateDate { get; set; }
        [NotMapped]
        public List<SendToLinkDetails> SendToLinkDetailsList { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("StyleRunningSMV")]
    public class RunningSMV
    {
        public long StyleRunningSMVId { get; set; }
        public int StyleId { get; set; }
        public int FactoryId { get; set; }
        public decimal RunningKnittSMV { get; set; }
        public decimal ActualKnittSMV { get; set; }
        public string Reason { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}

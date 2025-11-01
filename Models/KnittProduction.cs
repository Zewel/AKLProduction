using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("KnittProductionNew")]
    public class KnittProduction
    {
        [Key]
        public int KnnitProductionId { get; set; }
        public int CompanyId { get; set; }
        public int StyleId { get; set; }
        public int PoId { get; set; }
        public int OperatorId { get; set; }
        public int ShiftId { get; set; }
        public int? ZoneId { get; set; }
        public string IssueCardNo { get; set; }
        public int KnnitingSizeId { get; set; }
        public int? MachineId { get; set; }

        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public int KnittQty { get; set; }
        public int? IssueQty { get; set; }
        public decimal? IssueLBS { get; set; }
        public decimal? ReceivedLBS { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string LotNo { get; set; }
        public int PlanningSlotDetailsId { get; set; }
        public bool? SendToLink { get; set; }
        public int YarnLotId { get; set; }
        public int KntOperationId { get; set; }
        public bool IsNoCount { get; set; }
        public bool IsReceived { get; set; }
        [NotMapped]
        public bool IsNoCountCopy { get; set; }
    }
}

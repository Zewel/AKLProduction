using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    public class SendToWashMaster
    {
        public long WashMasterId { get; set; }
        public bool IsOwnWashPlant { get; set; }
        public int? FromFactory { get; set; }
        public int? ToFactory { get; set; }
        public string SendToWashCode { get; set; }
        public string OutSideWashPlantName { get; set; }
        public string OutSideWashPlantAddress { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string ThroughPerson { get; set; }
        public DateTime? SendDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsDelete { get; set; }
        public string ReasonOfDelete { get; set; }
        public int? DeleteBy { get; set; }
        public DateTime? DeleteDate { get; set; }
        public string Remarks { get; set; }
        public List<SendToWashDetails> SendToWashDetailsList { get; set; }

        public List<SendToWashSizeSubDetails> SendToWashSizeSubDetailsList { get; set; }
    }
}

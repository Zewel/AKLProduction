using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{

    [Table("BOMCheckInfo")]
    public class BOMCheckInfo
    {
        [Key]
        public long BOMCheckInfoId { get; set; }
        public int StyleId { get; set; }
        public string StyleNumber { get; set; }
        public string StyleDescription { get; set; }
        public string BuyerName { get; set; }
        public string GaugeName { get; set; }
        public int TotalStyleQty { get; set; }
        public string MerName { get; set; }
        public string TeamName { get; set; }
        public DateTime ConfDate { get; set; }
        public DateTime FirsPoDelDate { get; set; }
        public byte[] StyleImage { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string StyleHistory { get; set; }
        public List<BOMCheckStyleHistory> bOMCheckStyleHistories { get; set; }
        public List<BOMCheckExtraInfo> bOMCheckExtraInfos { get; set; }
        public List<BOMCheckMissingInfo> bOMCheckMissingInfos { get; set; }

        public List<BOMCheckShadeInfo> bOMCheckShadeInfos { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{

    [Table("BOMCheckExtraInfo")]
    public class BOMCheckExtraInfo
    {
        [Key]
        public long BOMCheckStyleExtraItemId { get; set; }
        public long? BOMCheckInfoId { get; set; }
        public string Catagory { get; set; }
        public string SubCatagory { get; set; }
        public string Cons { get; set; }
        public string Dimn { get; set; }
        public string Height { get; set; }
        public string ItemCount { get; set; }
        public string Itemcolor { get; set; }
        public string Shade { get; set; }
        public string Size { get; set; }
        public string GSM { get; set; }
        public string Line { get; set; }
        public string Unit { get; set; }
        public decimal? BOMQty { get; set; }
        public decimal? WOQty { get; set; }
        public decimal? AvgPrice { get; set; }
        public decimal? ExtraQty { get; set; }
        public string Remarks { get; set; }
    }
}

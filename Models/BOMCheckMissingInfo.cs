using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    [Table("BOMCheckMissingInfo")]
    public class BOMCheckMissingInfo
    {
        [Key]
        public long BOMCheckStyleMissingInfo { get; set; }
        public long? BOMCheckInfoId { get; set; }
        public string Catagory { get; set; }
        public string SubCatagory { get; set; }
        public string Color { get; set; }
        public decimal? AppQty { get; set; }
        public string Remarks { get; set; }
    }
}

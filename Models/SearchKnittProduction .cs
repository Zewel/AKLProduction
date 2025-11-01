using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{

    public class SearchKnittProduction
    {
       
        public int? CompanyId { get; set; }
        public int? StyleId { get; set; }
        public int? PoId { get; set; }
        public int? OperatorId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ReceivedDate { get; set; }
        public int IssueNotRec { get; set; }
    }
}

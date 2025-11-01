using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    public class KnittOperator
    {
        public int KnittOperatiorId { get; set; }
        public string OperatorName { get; set; }
        public int CompanyId { get; set; }
        public bool IsActive { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
}

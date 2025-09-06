using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Order
{
    public class StatisticInMonth
    {
        public Decimal? TotalRevenue { get; set; }
        public int? TotalOrder { get; set; }
        public int? TotalSuccessOrder { get; set; }
        public int? TotalCancelOrder { get; set; }
    }
}

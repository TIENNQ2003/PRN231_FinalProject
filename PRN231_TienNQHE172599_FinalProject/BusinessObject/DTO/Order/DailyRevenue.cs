using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Order
{
    public class DailyRevenue
    {
        public DateTime? Date { get; set; }
        public Decimal? TotalRevenue { get; set; }
    }
}

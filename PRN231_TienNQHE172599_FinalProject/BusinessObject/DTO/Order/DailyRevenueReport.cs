using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Order
{
    public class DailyRevenueReport
    {
        public DateOnly Date { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public Decimal ImportPrice { get; set; }
        public Decimal UnitPrice { get; set; }
        public Decimal SubtotalRevenue { get; set; }
    }
}

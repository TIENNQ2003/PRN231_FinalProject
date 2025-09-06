using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Order
{
    public class StatisticGeneral
    {
        public List<OrderAndNumberOfOrder> OrderAndNumberOfOrders { get; set; }
        public List<DailyRevenue> DailyRevenues { get; set; }
    }
}

using BusinessObject.DTO.OrderDetail;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Order
{
    public class CreateOrderRequest
    {
        public int? UserId { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal? TotalPrice { get; set; }
        public int? StatusId { get; set; }
        public string? DeliverAddress { get; set; }
        public string? Phone { get; set; }
        public string? ReceiverName { get; set; }
        public bool? IsDeleted { get; set; }
        public virtual ICollection<CreateOrderDetailRequest> OrderDetails { get; set; }
    }
}

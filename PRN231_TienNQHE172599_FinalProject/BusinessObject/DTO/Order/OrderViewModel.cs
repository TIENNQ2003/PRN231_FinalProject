using BusinessObject.DTO.OrderDetail;
using BusinessObject.DTO.Status;
using BusinessObject.DTO.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Order
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public int? UserId { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? RequireDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public decimal? TotalPrice { get; set; }
        public int? StatusId { get; set; }
        public string? DeliverAddress { get; set; }
        public string? Phone { get; set; }
        public string? ReceiverName { get; set; }
        public string StatusName { get; set; }
        public string FullName { get; set; }
        public string? AddressUser { get; set; }
        public string? PhoneUser { get; set; }
        public string? EmailUser { get; set; }
        public virtual ICollection<OrderDetailViewModel> OrderDetails { get; set; }


    }
}

using BusinessObject.DTO.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Cart
{
    public class CartViewModel
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int? Quantity { get; set; }
        public DateTime? DateInsert { get; set; }
        public decimal? Price { get; set; }
        public virtual ProductViewModel Product { get; set; }
    }
}

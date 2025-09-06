using System;
using System.Collections.Generic;

namespace BusinessObject.Models
{
    public partial class Product
    {
        public Product()
        {
            Carts = new HashSet<Cart>();
            OrderDetails = new HashSet<OrderDetail>();
            ProductImages = new HashSet<ProductImage>();
        }

        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int? CategoryId { get; set; }
        public string? Description { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? UnitinStock { get; set; }
        public float? Discount { get; set; }
        public bool? Status { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal? ImportPrice { get; set; }
        public decimal? ImportPriceShow { get; set; }
        public DateTime? DateImport { get; set; }
        public int? QuantityImport { get; set; }

        public virtual Category? Category { get; set; }
        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual ICollection<ProductImage> ProductImages { get; set; }
    }
}

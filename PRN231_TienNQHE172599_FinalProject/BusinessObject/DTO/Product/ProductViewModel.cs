using BusinessObject.DTO.Category;
using BusinessObject.DTO.ProductImage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Product
{
    public class ProductViewModel
    {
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

        public string CategoryName { get; set; }
        public virtual ProductImageViewModel ProductImages { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.ProductImage
{
    public class ProductImageViewModel
    {
        public int ImageId { get; set; }
        public int ProductId { get; set; }
        public bool DefaultImage { get; set; }
        public string? ImageUrl { get; set; }
    }
}

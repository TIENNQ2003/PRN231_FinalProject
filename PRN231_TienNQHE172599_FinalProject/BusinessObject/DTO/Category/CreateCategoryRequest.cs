using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Category
{
    public class CreateCategoryRequest
    {
        [Required]
        public string? CategoryName { get; set; }
        public bool? Status { get; set; }
        public bool? IsDeleted { get; set; }
    }
}

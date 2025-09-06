using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.User
{
    public class CreateUserRequest
    {
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? PassWord { get; set; }
        public int? RoleId { get; set; }
        public bool? Status { get; set; }
        public bool? IsDeleted { get; set; }
    }
}

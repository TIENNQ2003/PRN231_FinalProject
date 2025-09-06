using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.User
{
    public class UpdateUserRequest
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public bool? Gender { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }
        //public string? PassWord { get; set; }
        public int? RoleId { get; set; }
        public bool? Status { get; set; }
        public bool? IsDeleted { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.User
{
    public class ChangePasswordRequest
    {
        public int UserId { get; set; }
        public string CurrentPassword {  get; set; }
        public string NewPassword {  get; set; }
    }
}

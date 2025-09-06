using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.User
{
    public class TokenViewModel
    {
      
        public string Code { get; set; }
       
        public double Expiration { get; set; }
       
        public int LifeTime { get; set; }
        public UserViewModel UserProfile { get; set; }
        public TokenViewModel()
        {

        }
        public TokenViewModel(string code, double expiration, int lifeTime, UserViewModel userProfile)
        {
            Code = code;
            Expiration = expiration;
            LifeTime = lifeTime;
            UserProfile = userProfile;
        }
    }
}

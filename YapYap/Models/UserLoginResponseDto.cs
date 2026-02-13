using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YapYap.Models
{
    public class UserLoginResponseDto
    {
        public string token { get; set; }
        public UserRegisterDto User { get; set; }
    }
}

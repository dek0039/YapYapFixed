using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YapYap.Models;

namespace YapYap.Sessions
{
   public class Session
    {

        public static UserRegisterDto CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;
        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}

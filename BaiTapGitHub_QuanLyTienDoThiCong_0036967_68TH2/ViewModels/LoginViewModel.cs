using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public class LoginViewModel
    {
        public bool Login(string username, string password)
        {
            return username == "admin" && password == "123";
        }
    }
}

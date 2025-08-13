using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public bool IsSignIn { get; set; }
        public bool RememberMe { get; set; }

        public User(string login, string password , bool isSignIn, bool rememberMe)
        {
            Login = login;
            Password = password;
            IsSignIn = isSignIn;
            RememberMe = rememberMe;
        } 
    }
}

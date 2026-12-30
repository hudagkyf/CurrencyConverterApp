using System;
using System.Collections.Generic;
using System.Text;

namespace Currency_ConverterApp
{
    
    
        public class AuthService
        {
            private const string ValidUsername = "Admin";
            private const string ValidPassword = "123";

            public bool ValidateLogin(string username, string password)
            {
                return username?.Trim() == ValidUsername && password == ValidPassword;
            }
        }
  
}  




using System;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Services
{
    public class AuthService : IAuthService
    {
        private const string ValidUsername = "Admin";
        private const string ValidPassword = "123";

        public bool Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            return string.Equals(username.Trim(), ValidUsername, StringComparison.Ordinal)
                && string.Equals(password, ValidPassword, StringComparison.Ordinal);
        }
    }
}

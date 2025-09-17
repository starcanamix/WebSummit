namespace Inovatec.WebSummit.Common.Helper
{
    public class PasswordHelper
    {
        public static bool Verify(string password, string userPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, userPassword);
        }

        public static string EncryptPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

    }
}
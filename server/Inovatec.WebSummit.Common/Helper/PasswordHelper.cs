namespace Inovatec.WebSummit.Common.Helper
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Verifies whether the provided plain-text password matches the hashed password stored for the user.
        /// </summary>
        /// <param name="password">The plain-text password to verify.</param>
        /// <param name="userPassword">The hashed password stored for the user.</param>
        /// <returns><c>true</c> if the password matches; otherwise, <c>false</c>.</returns>
        public static bool Verify(string password, string userPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, userPassword);
        }

        /// <summary>
        /// Encrypts a plain-text password using the BCrypt hashing algorithm.
        /// </summary>
        /// <param name="password">The plain-text password to encrypt.</param>
        /// <returns>The hashed version of the password.</returns>
        public static string EncryptPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

    }
}
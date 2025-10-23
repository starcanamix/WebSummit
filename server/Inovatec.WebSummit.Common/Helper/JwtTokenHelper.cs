using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Models.Entity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Inovatec.WebSummit.Common.Helper
{
    public static class JwtTokenHelper
    {
        /// <summary>
        /// Creates a JWT token for a sepcified user, containing identity claims and a criptographic signature.
        /// </summary>
        /// <param name="user">The user for whom the token is being generated.</param>
        /// <returns>A signed JWT token containing user claims such as ID, name and email.</returns>
        public static string CreateToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(ConfigProvider.JwtKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.FirstName + " " +  user.LastName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(ConfigProvider.JwtExpire),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Checks whether a given JWT token has expired based on its "exp" claim.
        /// Decodes the token payload and compares the expiration timestamp with the current UTC time.
        /// </summary>
        /// <param name="token">The JWT token string to validate.</param>
        /// <returns>True if the token is expired or invalid; otherwise, false.</returns>
        public static bool IsTokenExpired(string token)
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return true;

            var payload = parts[1];
            var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(PadBase64(payload)));
            var claims = JsonHelper.DeserializeObject<Dictionary<string, object>>(json);

            if (claims.TryGetValue("exp", out var expValue))
            {
                var expUnix = Convert.ToInt64(expValue);
                var expDate = DateTimeOffset.FromUnixTimeSeconds(expUnix);
                return expDate < DateTimeOffset.UtcNow;
            }

            return true;
        }

        /// <summary>
        /// Pads a Base64 string to ensure it has the correct length for decoding.
        /// Adds '=' characters as needed to make the string length a multiple of 4.
        /// </summary>
        /// <param name="base64">The Base64 string to pad.</param>
        /// <returns>A properly padded Base64 string.</returns>
        private static string PadBase64(string base64)
        {
            return base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
        }
    }
}
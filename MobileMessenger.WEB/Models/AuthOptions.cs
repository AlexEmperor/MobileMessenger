using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace MobileMessenger.WEB.Models
{
    public class AuthOptions
    {
        public const string ISSUER = "MyValidIssuer";

        public const string AUDIENCE = "MyValidAudience";

        private const string KEY = "mysupersecret_secretkey!98712234";

        public const int LIFETIME = 10;

        public static SymmetricSecurityKey GetSymmetricSecurityKey()
        {
            return new SymmetricSecurityKey(Encoding.ASCII.GetBytes(KEY));
        }
    }
}

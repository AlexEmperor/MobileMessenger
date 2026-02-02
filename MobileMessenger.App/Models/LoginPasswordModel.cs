using System.Text;

namespace MobileMessenger.App.Models
{
    public class LoginPasswordModel
    {
        public string Login { get; private set; }
        public string Password { get; private set; }

        public LoginPasswordModel(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public string GetEncoded()
        {
            return Convert.ToBase64String(Encoding.Latin1.GetBytes($"{Login}:{Password}"));
        }
    }
}

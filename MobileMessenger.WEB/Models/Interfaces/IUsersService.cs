using System.Security.Claims;

namespace MobileMessenger.WEB.Models.Interfaces
{
    public interface IUserService
    {
        UserModel Create(UserModel model);

        UserModel Update(UserModel model);

        UserModel Get(string email);

        UserModel Get(string email, string password);

        (string login, string password) GetUserLoginPassFromBasicAuth(HttpRequest request);

        ClaimsIdentity GetIdentity(string email, string password, out int userId);

        void Delete(int id);
    }
}

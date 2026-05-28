using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public interface IUserService
    {
        User Login(string username, string password);

        int Register(string username, string password, string email, string firstName, string lastName);

        User GetUserById(int userId);
    }
}

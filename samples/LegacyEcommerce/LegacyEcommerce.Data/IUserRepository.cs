using LegacyEcommerce.Models;

namespace LegacyEcommerce.Data
{
    public interface IUserRepository
    {
        User Login(string username, string password);

        int Register(string username, string password, string email, string firstName, string lastName);

        User GetUserById(int userId);
    }
}

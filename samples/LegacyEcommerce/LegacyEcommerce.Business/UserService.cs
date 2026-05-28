using LegacyEcommerce.Data;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public User Login(string username, string password)
        {
            return _repository.Login(username, password);
        }

        public int Register(string username, string password, string email,
                           string firstName, string lastName)
        {
            return _repository.Register(username, password, email, firstName, lastName);
        }

        public User GetUserById(int userId)
        {
            return _repository.GetUserById(userId);
        }
    }
}
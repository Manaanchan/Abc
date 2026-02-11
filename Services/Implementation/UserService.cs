using Abc.Context;
using Abc.Models;
using Abc.Repositories.Implementations;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementation
{
    public class UserService : IUserService
    {
        IUserRepository userRepository = new UserRepository();
        public User? Login(string email, string password)
        {
            var user = userRepository.GetUser(email);
            if(user == null)
            {
                return null;
            }
            if(user.Password != password)
            {
                return null;
            }

            return user;
        }

    }
}
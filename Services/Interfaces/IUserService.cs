using Abc.Models;

namespace Abc.Services.Interfaces
{
    public interface IUserService
    { 
        User? Login(string email, string password);
    }
}
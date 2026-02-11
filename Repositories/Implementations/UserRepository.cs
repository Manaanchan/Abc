using Abc.Context;
using Abc.Models;
using Abc.Repositories.Interfaces;

namespace Abc.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        public void Add(User user)
        {
            AbcContext.Users.Add(user);
            
            string userString = $"{user.Id}\t{user.Email}\t{user.Password}\t{user.Role}";

            using (var str = new StreamWriter(AbcContext.UserFile, true))
            {
                str.WriteLine(userString);
            }
        }

        public User? GetUser(string email)
        {
            foreach (var item in AbcContext.Users)
            {
                if(item.Email == email)
                {
                    return item;
                }
            }
            return null;
        }

        public bool IsExist(string email)
        {
            foreach(var item in AbcContext.Users) 
            {
                if(item.Email == email)
                {
                    return true;
                }
            }
            return false;
        }

        public int UsersCount()
        {
            return AbcContext.Users.Count;
        }

    }
}
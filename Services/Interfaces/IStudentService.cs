using Abc.Models;

namespace Abc.Services.Interfaces
{
    public interface IStudentService
    {
       Student? RegisterStudent(string email, string password, string name, string address);
    }
}
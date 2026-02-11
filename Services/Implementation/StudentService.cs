using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Abc.Context;
using Abc.Models;
using Abc.Repositories.Implementations;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementation
{
    public class StudentService : IStudentService
    {
        IStudentRepository studentRepository = new StudentRepository();
        IUserRepository userRepository = new UserRepository();

        public Student? RegisterStudent(string email, string password, string name, string address)
        {
            var isExist = userRepository.IsExist(email);
            if(isExist == true)
            {
                return null;
            }

            var user = new User
            {
                Id = userRepository.UsersCount() + 1,
                Email = email,
                Password = password,
                Role = "app_student"
            };

            userRepository.Add(user);

            var student = new Student
            {
                Id = studentRepository.StudentCount() + 1,
                Email = email,
                AdminNumber = 23,
                Name = name,
                Address = address,
            };
            studentRepository.Add(student);
            return student;
        }

    }
}
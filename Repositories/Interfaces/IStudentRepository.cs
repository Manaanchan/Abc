using Abc.Models;

namespace Abc.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        void Add(Student student);
        Student? GetStudent(string email);
        List<Student> GetAllStudents();
        int StudentCount();
        
    }
}
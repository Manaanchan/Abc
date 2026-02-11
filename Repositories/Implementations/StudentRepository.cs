using Abc.Context;
using Abc.Models;
using Abc.Repositories.Interfaces;

namespace Abc.Repositories.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        public void Add(Student student)
        {
            AbcContext.Students.Add(student);

            string stringStudent = $"{student.Id}\t{student.Name}\t{student.AdminNumber}\t{student.Address}\t{student.Email}";
            using (StreamWriter str = new StreamWriter (AbcContext.StudentFile,true))
            {
                str.WriteLine(stringStudent);
            }
        }

        public List<Student> GetAllStudents()
        {
            return AbcContext.Students;
        }

        public Student? GetStudent(string email)
        {
            foreach (var item in AbcContext.Students)
            {
                if(item.Email == email)
                {
                    return item;
                }
            }
            return null;
        }

        public int StudentCount()
        {
           return AbcContext.Students.Count;
        }
    }
}
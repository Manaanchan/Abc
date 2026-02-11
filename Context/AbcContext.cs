using Abc.Models;

namespace Abc.Context
{
    public class AbcContext
    {
        //In-Memory
        public static List<User> Users  = new List<User>();
        public static List<Student> Students  = new List<Student>();

        //Files
        public const string UserFile = @"C:\Users\mudat\OneDrive\Desktop\Abc\Users.txt";
        public const string StudentFile = @"C:\Users\mudat\OneDrive\Desktop\Abc\Students.txt";
    }
}
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Abc.Models;
using Abc.Services.Implementation;
using Abc.Services.Interfaces;

namespace Abc.Menu
{
    public class MainMenu
    {
        IStudentService studentService = new StudentService();
        IUserService userService = new UserService();
        public void StartApp()
        {
            Console.WriteLine("Welcome to stud reg app \n1. register \n2. login \n3. logout");
            string response = Console.ReadLine()!;

            if (response == "1")
            {
                Register();
                StartApp();
            }
            else if (response == "2")
            {
                Login();
                StartApp();
            }
            else if (response == "3")
            {
                Console.WriteLine("Thank u");
            }
            else
            {
                Console.WriteLine("Invalid input");
                StartApp();
            }

        }

        public void Register()
        {
            Console.Write("enter your email : ");
            string email = Console.ReadLine()!;

            Console.Write("enter your passWord : ");
            string password = Console.ReadLine()!;
            Console.Write("enter your name : ");
            string name = Console.ReadLine()!;
            Console.Write("enter your Address : ");
            string address = Console.ReadLine()!;

            Student response = studentService.RegisterStudent(email, password, name, address)!;
            if (response == null)
            {
                Console.Write("registration fail ");

            }
            else
            {
                Console.Write("registration sucessful");

            }
        }

        public void Login()
        {
            Console.Write("enter your Email : ");
            string email = Console.ReadLine()!;
            Console.Write("enter your PassWord : ");
            string password = Console.ReadLine()!;

            var response = userService.Login(email, password);
            if (response == null)
            
            {
                Console.Write("login fail ");

            }
            else
            {
                Console.Write("login sucessful");

            }
        
        }

    }
}
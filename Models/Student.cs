namespace Abc.Models
{
    public class Student
    {
        public int Id{get; set;}
        public string AdminNumber{get; set;} = default!;
        public string Name{get; set;} = default!;
        public string Email{get; set;} = default!;
        public string Address{get; set;} = default!;
    }
}
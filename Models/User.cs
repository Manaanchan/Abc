namespace Abc.Models
{
    public class User
    {
        public int Id{get; set;}
        public string Email{get; set;} = default!;
        public string Password{get; set;} = default!;
        public string Role{get; set;} = default!;
    }
}
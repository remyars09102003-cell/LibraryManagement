namespace LibraryManagement.Dtos
{
    public class LoginDto
    {
        //public string Title { get; set; }

        //public string Author { get; set; }
        public object Username { get; internal set; }
        public string Password { get; internal set; }
    }
}

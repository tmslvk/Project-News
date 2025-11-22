using System.ComponentModel.DataAnnotations;

namespace webapi.DTO
{
    public class UserRegDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Lastname { get; set; }
        public string Firstname { get; set; }
        public string Username { get; set; }
    }
}

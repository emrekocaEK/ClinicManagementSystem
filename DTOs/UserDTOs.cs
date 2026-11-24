using ClinicManagement.Models;

namespace ClinicManagement.DTOs
{

    //public class User
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; } = string.Empty;
    //    public string Surname { get; set; } = string.Empty;
    //    public string PhoneNumber { get; set; } = string.Empty;
    //    public int RoleId { get; set; }
    //    public Role Role { get; set; } = null!;
    //    public int IsActivate { get; set; }
    //}
    public class CreateUserDto
    {
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; }
    }

    public class UpdateUserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public bool IsActivate { get; set; }
    }
}

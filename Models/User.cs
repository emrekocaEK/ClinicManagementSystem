using System.Diagnostics.CodeAnalysis;

namespace ClinicManagement.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password {  get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public bool IsActivate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

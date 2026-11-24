using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Account
{
        public class UserViewModel
        {
            [Required]
            public int Id { get; set; }
            [Required]
                public string Name { get; set; } = string.Empty;
            [Required]
            public string Surname { get; set; } = string.Empty;
            [Required]
            public string FullName => $"{Name} {Surname}";
            public string Email { get; set; } = string.Empty;
            public string? PhoneNumber { get; set; }
            public DateTime CreatedAt { get; set; }
            public bool IsActivate { get; set; }
        }
}

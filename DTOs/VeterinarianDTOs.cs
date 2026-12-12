
namespace ClinicManagement.DTOs
{

    //public class Veterinarian
    //{
    //    public int Id { get; set; }
    //    public int UserId { get; set; }
    //    public User User { get; set; } = null!;
    //    public string FullName { get; set; } = string.Empty;// direkt kullanıcının adı soyadına buradan bakalım tablo birleştirmeyelim.
    //    public int ProfessionId { get; set; }
    //    public string ProfessionName { get; set; } = null!;
    //    public Profession Profession { get; set; } = null!;
    //    public int LicenseNumber { get; set; }
    //    public int ClinicId { get; set; } // tek bir kliniğe bağlı olacağından içine yerleştirdik.
    //}
    public class CreateVeterinarianDto
    {
        public CreateUserDto NewUser { get; set; } = new CreateUserDto();
        public int ProfessionId { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public int ClinicId { get; set; }

        public List<CreateVeterinarianAvailabilityDto> Availabilities { get; set; } = new();
    }

    public class UpdateVeterinarianDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        public int ProfessionId { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public int ClinicId { get; set; }

        public List<UpdateVeterinarianAvailabilityDto> Availabilities { get; set; } = new();
    }
}

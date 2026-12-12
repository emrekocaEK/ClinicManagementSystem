using ClinicManagement.ViewModels.VeterinarianAvailability;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Veterinarian
{
    public class UpdateVeterinarianViewModel
    {
        public int Id { get; set; }

        // User bilgileri
        [Required(ErrorMessage = "İsim zorunludur.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Soyisim zorunludur.")]
        public string Surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email giriniz.")]
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        // Veterinarian bilgileri
        [Range(1, int.MaxValue)]
        public int ProfessionId { get; set; }
        [Required]
        public string LicenseNumber { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }

        // Dropdown seçenekleri
        public List<SelectListItem> Professions { get; set; } = new();
        public List<SelectListItem> Clinics { get; set; } = new();
        public List<VeterinarianAvailabilityViewModel> Availabilities { get; set; } = new();
    }
}

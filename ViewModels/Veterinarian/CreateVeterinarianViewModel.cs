using ClinicManagement.ViewModels.Account;
using ClinicManagement.ViewModels.VeterinarianAvailability;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Veterinarian
{
    public class CreateVeterinarianViewModel
    {
        // Kullanıcı bilgileri
        public RegisterViewModel User { get; set; } = new();

        // Veteriner bilgileri
        [Range(1, int.MaxValue, ErrorMessage = "Uzmanlık seçmelisiniz.")]
        public int ProfessionId { get; set; }

        [Required(ErrorMessage = "Lisans numarası zorunludur.")]
        public string LicenseNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Klinik seçmelisiniz.")]
        public int ClinicId { get; set; }

        // Dropdown seçenekleri
        public List<SelectListItem> Professions { get; set; } = new();
        public List<SelectListItem> Clinics { get; set; } = new();

        public List<VeterinarianAvailabilityViewModel> Availabilities { get; set; } = new();
    }
}

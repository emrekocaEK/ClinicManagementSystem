using ClinicManagement.ViewModels.Animal;
using ClinicManagement.ViewModels.Service;
using ClinicManagement.ViewModels.Veterinarian;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Appointment
{
    public class CreateAppointmentViewModel
    {
        [Required(ErrorMessage = "Lütfen bir hayvan seçin.")]
        public int? AnimalId { get; set; }

        [Required(ErrorMessage = "Lütfen bir hizmet seçin.")]
        public int? ServiceId { get; set; }

        [Required(ErrorMessage = "Lütfen bir veteriner seçin.")]
        public int? VeterinarianId { get; set; }

        [Required(ErrorMessage = "Lütfen randevu tarihi ve saati seçin.")]
        public DateTime? StartAt { get; set; }

        // Sayfada gösterilecek listeler
        public List<AnimalOptionViewModel> Animals { get; set; } = new();

        public List<ServiceOptionViewModel> Services { get; set; } = new();

        public List<VeterinarianOptionViewModel> Veterinarians { get; set; } = new();

        // Hata durumunda hangi aşamaya dönüleceğini tutar.
        public int CurrentStep { get; set; } = 0;
    }
}

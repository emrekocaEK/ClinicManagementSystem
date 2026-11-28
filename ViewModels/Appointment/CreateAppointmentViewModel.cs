using ClinicManagement.ViewModels.Animal;
using ClinicManagement.ViewModels.Clinic;
using ClinicManagement.ViewModels.Service;
using ClinicManagement.ViewModels.Veterinarian;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Appointment
{
    public class CreateAppointmentViewModel
    {
        [Required(ErrorMessage = "Lütfen bir hayvan seçin.")]
        [Range(1, int.MaxValue)]
        public int? AnimalId { get; set; }


        [Required(ErrorMessage = "Lütfen bir klinik seçin.")]
        [Range(1, int.MaxValue)]
        public int? ClinicId { get; set; }


        [Required(ErrorMessage = "Lütfen bir hizmet seçin.")]
        [Range(1, int.MaxValue)]
        public int? ServiceId { get; set; }


        [Required(ErrorMessage = "Lütfen bir veteriner seçin.")]
        [Range(1, int.MaxValue)]
        public int? VeterinarianId { get; set; }


        [Required(ErrorMessage = "Lütfen randevu tarihi ve saati seçin.")]
        public DateTime? StartAt { get; set; }


        public List<AnimalOptionViewModel> Animals { get; set; } = new();

        public List<OptionClinicViewModel> Clinics { get; set; } = new();

        public List<ServiceOptionViewModel> Services { get; set; } = new();

        public List<VeterinarianOptionViewModel> Veterinarians { get; set; } = new();


        public int CurrentStep { get; set; } = 0;
    }
}

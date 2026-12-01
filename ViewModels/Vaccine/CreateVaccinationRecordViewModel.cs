using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Vaccine
{
    public class CreateVaccinationRecordViewModel
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(150)]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uygulama tarihi zorunludur.")]
        public DateTime? ApplicationDate { get; set; }

        public DateTime? NextDoseDate { get; set; }
    }
}

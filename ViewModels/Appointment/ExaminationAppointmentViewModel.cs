using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Appointment
{
    public class ExaminationAppointmentViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Muayene notu zorunludur.")]
        public string ExaminationNote { get; set; } = string.Empty;
    }
}

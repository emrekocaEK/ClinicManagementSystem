using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.ViewModels.Appointment
{
    public class RejectAppointmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Reddetme sebebi zorunludur.")]
        public string RejectReason { get; set; } = string.Empty;
    }
}

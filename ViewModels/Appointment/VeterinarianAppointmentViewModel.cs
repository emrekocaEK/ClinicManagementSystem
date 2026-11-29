using ClinicManagement.Enums;

namespace ClinicManagement.ViewModels.Appointment
{
    public class VeterinarianAppointmentViewModel
    {
        public int Id { get; set; }

        public string AnimalName { get; set; } = string.Empty;

        public string ServiceName { get; set; } = string.Empty;

        public DateTime StartAt { get; set; }

        public DateTime EndAt { get; set; }

        public float PriceAtBooking { get; set; }

        public AppointmentStateEnum State { get; set; }

        public string? ExaminationNote { get; set; }

        public string? RejectReason { get; set; }
    }
}

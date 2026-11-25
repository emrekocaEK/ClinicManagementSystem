using ClinicManagement.Enums;

namespace ClinicManagement.ViewModels.Appointment
{
    public class AppointmentViewModel
    {
        public int Id { get; set; }
        public string AnimalName { get; set; } = string.Empty;
        public string VeterinarianName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal PriceAtBooking { get; set; }
        public AppointmentStateEnum State { get; set; }
        public string? ExaminationNote { get; set; }
        public string? RejectReason { get; set; }

        public string StateText { get; set; } = string.Empty; // gösterilecek metin
        public string StateCssClass { get; set; } = string.Empty; // arayüzdeki sınıfı ayarlamak için
    }
}

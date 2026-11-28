using ClinicManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; } = null!;

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public float PriceAtBooking { get; set; }

        public string? ExaminationNote { get; set; }
        public string? RejectReason { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;

        public AppointmentStateEnum State { get; set; }
            = AppointmentStateEnum.Pending;
    }
}

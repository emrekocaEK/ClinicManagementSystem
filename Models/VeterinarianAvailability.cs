namespace ClinicManagement.Models
{
    public class VeterinarianAvailability
    {
        public int Id { get; set; }

        public DayOfWeek DayOfWeek { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; }

        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; } = null!;
    }
}

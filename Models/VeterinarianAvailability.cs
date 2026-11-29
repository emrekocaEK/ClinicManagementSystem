namespace ClinicManagement.Models
{
    public class VeterinarianAvailability
    {
        public int Id { get; set; }

        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; } // DateTime yerine TimeOnly kullandım çünkü DayOfWeek günü belirliyor.
        public TimeOnly EndTime { get; set; }
        public bool IsActive { get; set; }

        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; } = null!;
    }
}

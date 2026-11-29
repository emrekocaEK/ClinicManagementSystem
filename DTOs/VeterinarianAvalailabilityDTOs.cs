namespace ClinicManagement.DTOs
{

    //public class VeterinarianAvailability
    //{
    //    public int Id { get; set; }

    //    public DayOfWeek DayOfWeek { get; set; }
    //    public DateTime StartTime { get; set; }
    //    public DateTime EndTime { get; set; }
    //    public bool IsActive { get; set; }

    //    public int VeterinarianId { get; set; }
    //    public Veterinarian Veterinarian { get; set; } = null!;
    //}
    public class CreateVeterinarianAvailabilityDto
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int VeterinarianId { get; set; }
    }

    public class UpdateVeterinarianAvailabilityDto
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public bool IsActive { get; set; }
    }

}

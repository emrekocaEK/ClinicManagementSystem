namespace ClinicManagement.ViewModels.VeterinarianAvailability
{
    public class VeterinarianAvailabilityViewModel
    {
        public int Id { get; set; }

        public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;

        public TimeOnly StartTime { get; set; } = new(09, 00);

        public TimeOnly EndTime { get; set; } = new(12, 00);
    }
}
